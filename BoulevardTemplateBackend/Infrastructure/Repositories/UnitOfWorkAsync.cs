using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Exceptions;
using Application.Common.Interfaces.Db;
using Domain.Common;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Polly;

namespace Infrastructure.Repositories
{
    public sealed class UnitOfWorkAsync : IUnitOfWorkAsync
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction _transaction;
        private readonly IMediator _mediator;

        private List<BaseEvent> _eventsOfDeletedEntities = new List<BaseEvent>();// this for save DeletedEvents because EF Core removes entity that its state is Deleted from ChangeTracker,
                                                                                 // so we save DeletedEvents before call SaveChangesAsync and used them in DispatchDomainEvents
                                                                                 // to publish all DeletedEvents
        public UnitOfWorkAsync(AppDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null || _transaction.GetDbTransaction().Connection?.State != ConnectionState.Open)
            {
                // No active transaction, so no changes are saved
                throw new NoActiveTransactionException();
            }
            //get entities from ChangeTracker that will be deleted from DB and have DeletedEvent
            var entities = _context.ChangeTracker
                .Entries<BaseEntity>()
                .Where(e => e.State == EntityState.Deleted && e.Entity.DomainEvents.Any())
                .Select(e => e.Entity);

            // Save Events of deleted entities
            foreach (var entity in entities)
            {
                _eventsOfDeletedEntities.AddRange(entity.DomainEvents);
            }
            var res = await _context.SaveChangesAsync(cancellationToken);
            await DispatchDomainEvents(_context);
            return res;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if (_transaction != null && _transaction.GetDbTransaction().Connection?.State == ConnectionState.Open)
            {

                //await DispatchDomainEvents(_context);
                await _transaction.CommitAsync();
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null && _transaction.GetDbTransaction().Connection?.State == ConnectionState.Open)
            {
                await _transaction.RollbackAsync();
            }
        }

        public async Task DispatchDomainEvents(DbContext? context)
        {
            if (context == null) return;
            //get entities from ChangeTracker that have any events ( created or updated )
            var entities = context.ChangeTracker
                .Entries<BaseEntity>()
                .Where(e => e.Entity.DomainEvents.Any())
                .Select(e => e.Entity);

            var domainEvents = entities
                .SelectMany(e => e.DomainEvents)
                .ToList();

            if (domainEvents.Count > 0)// Case of created or updated Events
            {
                entities.ToList().ForEach(e => e.ClearDomainEvents());

                foreach (var domainEvent in domainEvents)
                    await _mediator.Publish(domainEvent);
            }

            if (_eventsOfDeletedEntities.Any())// Case of deleted Events
            {
                foreach (var domainEvent in _eventsOfDeletedEntities)
                    await _mediator.Publish(domainEvent);

                _eventsOfDeletedEntities.Clear();// clear after Publish events for current deleted events, and make it ready for saving new deleted events
            }
        }
        public void Dispose()
        {
            if (_transaction != null && _transaction.GetDbTransaction().Connection?.State == ConnectionState.Open)
            {
                _transaction.Dispose();
            }
        }
    }
}
