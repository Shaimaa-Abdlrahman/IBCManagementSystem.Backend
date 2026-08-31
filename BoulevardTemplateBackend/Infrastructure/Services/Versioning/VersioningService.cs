using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Extensions;
using Application.Common.Interfaces.Db;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Models.MongoModels;
using Application.Utilities;
using Application.Utilities.Attributes;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Mongo;
using Domain.Enums;
using Infrastructure.Utilities;
using MongoDB.Driver.Linq;
using ZstdSharp.Unsafe;
using VersionDetail = Domain.Entities.Mongo.VersionDetail;

namespace Infrastructure.Services.Versioning
{
    public class VersioningService : IVersioningService
    {
        private readonly IMongoVersionRepository _mongoVersionRepository;
        private readonly IMapper _mapper;

        public VersioningService(IMongoVersionRepository mongoVersionRepository,
                                      IMapper mapper)
        {
            _mongoVersionRepository = mongoVersionRepository;
            _mapper = mapper;
        }

        public async Task<string> AddVersion<T>(VersionChangeType changeType, string aggregatorEntityUniqueIdentifier, VersionEntityType versionEntityType, string userId = null,
                                    T oldEntity = default, T newEntity = default, string? rollbackedToVersionId = null, string? externalVersioningReasonId = null,
                                    ExternalVersioningReasonType? externalVersioningReasonType = null) where T : IVersionable
        {
            // Serialize old and new entity to JSON format
            var oldEntityJson = oldEntity != null ? oldEntity.ToJson() : string.Empty;
            var newEntityJson = newEntity != null ? newEntity.ToJson() : string.Empty;
            //compare the old and new entity to specify the differences and use them to make version details
            var fieldsChanges = CompareSpecificFields<T>(oldEntity, newEntity);
            //prepare domain entity of the version and details
            var version = new VersionMongo
            {
                AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                EntityType = typeof(T).AssemblyQualifiedName,
                OldEntity = oldEntityJson,
                NewEntity = newEntityJson,
                ChangeType = (int)changeType,
                ExternalVersioningReasonId = externalVersioningReasonId,
                ExternalVersioningReasonType = externalVersioningReasonType != null ? (int)externalVersioningReasonType : null,
                VersionEntityType = (int)versionEntityType,
                RollbackedToVersionId = rollbackedToVersionId
            };

            var versionDetails = fieldsChanges.Select(fieldChange => new VersionDetail
            {
                ChangeType = (int)fieldChange.ChangeType,
                NewValue = fieldChange.NewValue?.ToJson() ?? string.Empty,
                OldValue = fieldChange.OldValue?.ToJson() ?? string.Empty,
                UniqueIdentifierOfTheEntity = fieldChange.UniqueIdentifier,
                AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier
            }).ToList();
            // TODO : the code commented must be discussed, because in future we will terminate the update operations that 
            // have no changed values

            //if (versionDetails.Count > 0)
            //{
            //    version.VersionDetails = versionDetails;
            //    // map domain model to VersionMongoModel to make id familiar with MongoDB ObjectId
            //    var versionMongoModel = _mapper.Map<VersionMongoModel>(version);

            //    var result = await _mongoVersionRepository.AddAsync(versionMongoModel);
            //    return result._id;
            //}
            //else
            //    return null;

            version.VersionDetails = versionDetails;


            // Get Embedded Lists VersionDetails 
            List<Domain.Entities.Mongo.VersionDetail> embeddedListDetails = GetEmbeddedListDetails(oldEntity, newEntity, aggregatorEntityUniqueIdentifier);

            // Add embedded list changes to the version details
            version.VersionDetails.AddRange(embeddedListDetails);

            // map domain model to VersionMongoModel to make id familiar with MongoDB ObjectId
            var versionMongoModel = _mapper.Map<VersionModel>(version);

            var result = await _mongoVersionRepository.AddAsync(versionMongoModel);
            return result._id;
        }

        public async Task<string> AddVersion<T>(VersionChangeType changeType, string aggregatorEntityUniqueIdentifier, VersionEntityType versionEntityType, string? userId = null, List<T> oldEntities = null, List<T> newEntities = null, string? rollbackedToVersionId = null, string? externalVersioningReasonId = null, ExternalVersioningReasonType? externalVersioningReasonType = null) where T : IVersionable
        {
            try
            {
                oldEntities = oldEntities != null ? oldEntities : new List<T>();
                newEntities = newEntities != null ? newEntities : new List<T>();

                var oldEntitiesJson = oldEntities.Any() ? oldEntities.ToJson() : string.Empty;
                var newEntitiesJson = newEntities.Any() ? newEntities.ToJson() : string.Empty;
                //prepare domain entity of the version and details
                var version = new VersionMongo
                {
                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                    EntityType = typeof(T).AssemblyQualifiedName,
                    OldEntity = oldEntitiesJson,
                    NewEntity = newEntitiesJson,
                    ChangeType = (int)changeType,
                    ExternalVersioningReasonId = externalVersioningReasonId,
                    ExternalVersioningReasonType = externalVersioningReasonType != null ? (int)externalVersioningReasonType : null,
                    VersionEntityType = (int)versionEntityType,
                    RollbackedToVersionId = rollbackedToVersionId
                };
                var fieldsChanges = CompareLists<T>(oldEntities, newEntities);
                //------------
                List<VersionDetail> versionDetails = new List<VersionDetail>();
                foreach (var item in fieldsChanges)
                {
                    VersionDetail detail = new VersionDetail
                    {
                        ChangeType = (int)item.ChangeType,
                        NewValue = item.NewValue?.ToJson() ?? string.Empty,
                        OldValue = item.OldValue?.ToJson() ?? string.Empty,
                        UniqueIdentifierOfTheEntity = item.UniqueIdentifier,
                        AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                    };
                    var oldEntity = oldEntities.FirstOrDefault(e => typeof(T).GetProperty("Id").GetValue(e)!.ToString() == item.UniqueIdentifier);
                    var newEntity = newEntities.FirstOrDefault(e => typeof(T).GetProperty("Id").GetValue(e)!.ToString() == item.UniqueIdentifier);
                    var fieldsInnerChanges = CompareSpecificFields<T>(oldEntity, newEntity);
                    var versionInnerDetails = fieldsInnerChanges.Select(fieldChange => new VersionDetail
                    {
                        ChangeType = (int)fieldChange.ChangeType,
                        NewValue = fieldChange.NewValue?.ToJson() ?? string.Empty,
                        OldValue = fieldChange.OldValue?.ToJson() ?? string.Empty,
                        UniqueIdentifierOfTheEntity = fieldChange.UniqueIdentifier,
                        AggregatorEntityUniqueIdentifier = item.UniqueIdentifier
                    }).ToList();
                    List<Domain.Entities.Mongo.VersionDetail> embeddedListDetails = GetEmbeddedListDetails(oldEntity, newEntity, item.UniqueIdentifier);
                    versionInnerDetails.AddRange(embeddedListDetails);
                    detail.InnerDetails = versionInnerDetails;
                    versionDetails.Add(detail);
                }
                version.VersionDetails = versionDetails;
                var versionMongoModel = _mapper.Map<VersionModel>(version);

                var result = await _mongoVersionRepository.AddAsync(versionMongoModel);
                return result._id;
            }
            catch (Exception e)
            {
                throw;
            }

        }
        private List<Domain.Entities.Mongo.VersionDetail> GetEmbeddedListDetails<T>(T oldEntity, T newEntity, string aggregatorEntityUniqueIdentifier) where T : IVersionable
        {
            var embeddedListDetails = new List<Domain.Entities.Mongo.VersionDetail>();

            // Get properties marked with the EmbeddedList attribute
            //var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            //    .Where(prop => Attribute.IsDefined(prop, typeof(EmbeddedListAttribute)) &&
            //           prop.PropertyType.IsGenericType &&
            //           typeof(IEnumerable<IVersionable>).IsAssignableFrom(prop.PropertyType.GetGenericTypeDefinition().MakeGenericType(prop.PropertyType.GenericTypeArguments)));

            // Get properties marked with the EmbeddedList attribute
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(//Catch IEnumerable<IVersionable> properties
                       prop => (Attribute.IsDefined(prop, typeof(EmbeddedListAttribute)) &&
                       prop.PropertyType.IsGenericType &&
                       typeof(IEnumerable<IVersionable>).IsAssignableFrom(prop.PropertyType.GetGenericTypeDefinition().MakeGenericType(prop.PropertyType.GenericTypeArguments)))
                       ||
                       //Catch List of primitive type
                       ((Attribute.IsDefined(prop, typeof(EmbeddedListAttribute))) &&
                       prop.PropertyType.IsGenericType &&
                       prop.PropertyType.GetGenericTypeDefinition() == typeof(List<>) &&
                        (prop.PropertyType.GenericTypeArguments[0] == typeof(int) ||
                         prop.PropertyType.GenericTypeArguments[0] == typeof(float) ||
                         prop.PropertyType.GenericTypeArguments[0] == typeof(double) ||
                         prop.PropertyType.GenericTypeArguments[0] == typeof(bool) ||
                         prop.PropertyType.GenericTypeArguments[0] == typeof(char) ||
                         prop.PropertyType.GenericTypeArguments[0] == typeof(string) ||
                         prop.PropertyType.GenericTypeArguments[0] == typeof(Guid) ||
                         prop.PropertyType.GenericTypeArguments[0] == typeof(decimal)))
                       );

            foreach (var property in properties)
            {
                // Handle case: IEnumerable<IVersionable> properties
                if (typeof(IEnumerable<IVersionable>).IsAssignableFrom(property.PropertyType.GetGenericTypeDefinition().MakeGenericType(property.PropertyType.GenericTypeArguments)))
                {
                    var oldValue = oldEntity != null ? property.GetValue(oldEntity) as IEnumerable<IVersionable> : null;
                    var newValue = newEntity != null ? property.GetValue(newEntity) as IEnumerable<IVersionable> : null;

                    if (oldValue != null || newValue != null)
                    {
                        // Convert IEnumerable to List for compatibility with CompareLists method
                        var oldList = oldValue?.ToList() ?? new List<IVersionable>();
                        var newList = newValue?.ToList() ?? new List<IVersionable>();

                        // Call CompareLists method to get the changes
                        var listChanges = CompareLists(oldList, newList);
                        foreach (var change in listChanges)
                        {
                            embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                            {
                                ChangeType = (int)change.ChangeType,
                                NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                IsListItem = true,
                                ListPropertyName = property.Name
                            });
                        }
                    }

                }
                else //Handle case:  List of primitive type properties
                {
                    var primitiveType = property.PropertyType.GenericTypeArguments[0];
                    // Primitive type string case
                    if (primitiveType == typeof(string))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<string> : new List<string>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<string> : new List<string>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<string>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                    // Primitive type int case
                    else if (primitiveType == typeof(int))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<int> : new List<int>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<int> : new List<int>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<int>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                    //Primitive type bool case
                    else if (primitiveType == typeof(bool))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<bool> : new List<bool>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<bool> : new List<bool>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<bool>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                    //Primitive type Guid case
                    else if (primitiveType == typeof(Guid))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<Guid> : new List<Guid>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<Guid> : new List<Guid>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<Guid>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                    //Primitive type double case
                    else if (primitiveType == typeof(double))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<double> : new List<double>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<double> : new List<double>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<double>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                    //Primitive type char case
                    else if (primitiveType == typeof(char))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<char> : new List<char>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<char> : new List<char>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<char>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                    //Primitive type float case
                    else if (primitiveType == typeof(float))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<float> : new List<float>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<float> : new List<float>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<float>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                    //Primitive type decimal case
                    else if (primitiveType == typeof(decimal))
                    {
                        var oldList = oldEntity != null ? property.GetValue(oldEntity) as List<decimal> : new List<decimal>();
                        var newList = newEntity != null ? property.GetValue(newEntity) as List<decimal> : new List<decimal>();
                        if (oldList != null || newList != null)
                        {
                            // Call CompareLists method to get the changes
                            var listChanges = ComparePrimitiveLists<decimal>(oldList, newList);
                            foreach (var change in listChanges)
                            {
                                embeddedListDetails.Add(new Domain.Entities.Mongo.VersionDetail
                                {
                                    ChangeType = (int)change.ChangeType,
                                    NewValue = change.NewValue?.ToJson() ?? string.Empty,
                                    OldValue = change.OldValue?.ToJson() ?? string.Empty,
                                    UniqueIdentifierOfTheEntity = change.UniqueIdentifier,
                                    AggregatorEntityUniqueIdentifier = aggregatorEntityUniqueIdentifier,
                                    IsListItem = true,
                                    ListPropertyName = property.Name
                                });
                            }
                        }
                    }
                }
            }

            return embeddedListDetails;
        }


        private List<FieldChange> CompareLists<T>(List<T> oldEntities, List<T> newEntities) where T : IVersionable
        {
            var addedEntities = newEntities.Where(x => !oldEntities.Select(i => i.UniqueIdentifier).ToList().Contains(x.UniqueIdentifier)).ToList();
            var deletedEntities = oldEntities.Where(x => !newEntities.Select(i => i.UniqueIdentifier).ToList().Contains(x.UniqueIdentifier)).ToList();

            var otherEntities = newEntities.Where(x => oldEntities.Select(i => i.UniqueIdentifier).ToList().Contains(x.UniqueIdentifier)).ToList();

            var resultList = new List<FieldChange>();
            addedEntities.ForEach(x =>
            {
                resultList.Add(new FieldChange
                {
                    ChangeType = VersionChangeType.Added,
                    UniqueIdentifier = x.UniqueIdentifier,
                    NewValue = x,
                    OldValue = null
                });
            });

            deletedEntities.ForEach(x =>
            {
                resultList.Add(new FieldChange
                {
                    ChangeType = VersionChangeType.Deleted,
                    UniqueIdentifier = x.UniqueIdentifier,
                    NewValue = null,
                    OldValue = x
                });
            });



            otherEntities.ForEach(x =>
            {
                var oldValue = oldEntities.Where(v => v.UniqueIdentifier == x.UniqueIdentifier).FirstOrDefault();
                var newValue = newEntities.Where(v => v.UniqueIdentifier == x.UniqueIdentifier).FirstOrDefault();
                var changes = CompareSpecificFields<T>(oldValue, newValue, getAllFields: true);
                if (changes.Any())
                {
                    resultList.Add(new FieldChange
                    {
                        ChangeType = VersionChangeType.Modified,
                        UniqueIdentifier = x.UniqueIdentifier,
                        NewValue = newValue,
                        OldValue = oldValue
                    });
                }
            });


            return resultList;
        }

        private List<FieldChange> ComparePrimitiveLists<T>(List<T> oldEntities, List<T> newEntities)
        {
            try
            {
                var addedEntities = newEntities.Except(oldEntities).ToList();
                var deletedEntities = oldEntities.Except(newEntities).ToList();

                var otherEntities = newEntities.Intersect(oldEntities).ToList();

                var resultList = new List<FieldChange>();
                addedEntities.ForEach(x =>
                {
                    resultList.Add(new FieldChange
                    {
                        ChangeType = VersionChangeType.Added,
                        //UniqueIdentifier = x.UniqueIdentifier,
                        NewValue = x,
                        OldValue = null
                    });
                });

                deletedEntities.ForEach(x =>
                {
                    resultList.Add(new FieldChange
                    {
                        ChangeType = VersionChangeType.Deleted,
                        //UniqueIdentifier = x.UniqueIdentifier,
                        NewValue = null,
                        OldValue = x
                    });
                });



                //otherEntities.ForEach(x =>
                //{
                //    var oldValue = oldEntities.Where( v == x).FirstOrDefault();
                //    var newValue = newEntities.Where(v => v.UniqueIdentifier == x.UniqueIdentifier).FirstOrDefault();
                //    var changes = CompareSpecificFields<T>(oldValue, newValue, getAllFields: true);
                //    if (changes.Any())
                //    {
                //        resultList.Add(new FieldChange
                //        {
                //            ChangeType = VersionChangeType.Modified,
                //            UniqueIdentifier = x.UniqueIdentifier,
                //            NewValue = newValue,
                //            OldValue = oldValue
                //        });
                //    }
                //});


                return resultList;

            }
            catch (Exception ex)
            {
                throw;
            }

        }


        public List<FieldChange> CompareSpecificFields<T>(T oldObj, T newObj, bool getAllFields = false) where T : IVersionable
        {
            var changes = new List<FieldChange>();
            var fieldNames = VersioningUtilities.GetFieldsThatNeedToBeVersioned<T>(getAllFields);
            var properties = typeof(T).GetProperties().Where(p => fieldNames.Contains(p.Name));

            foreach (var property in properties)
            {
                var oldValue = oldObj != null ? property.GetValue(oldObj) : null;
                var newValue = newObj != null ? property.GetValue(newObj) : null;
                var changeType = VersionChangeType.Modified;

                if (oldValue == null)
                {
                    changeType = VersionChangeType.Added;
                }
                else if (newValue == null)
                {
                    changeType = VersionChangeType.Deleted;
                }

                if (!object.Equals(oldValue, newValue))
                {
                    changes.Add(new FieldChange
                    {
                        UniqueIdentifier = property.Name,
                        OldValue = oldValue,
                        NewValue = newValue,
                        ChangeType = changeType
                    });
                }
            }

            return changes;
        }

        public IQueryable<VersionModel> GetAll()
        {
            return _mongoVersionRepository.GetAllAsQueryable();
        }

        public async Task<List<Domain.Entities.Mongo.VersionDetail>> GetVersionDetails(string id)
        {
            var x = await _mongoVersionRepository.GetVersionDetails(id);
            return x;

        }

        public async Task<VersionModel> GetById(string id)
        {
            return await _mongoVersionRepository.GetByIdAsync(id);
        }


    }
}
