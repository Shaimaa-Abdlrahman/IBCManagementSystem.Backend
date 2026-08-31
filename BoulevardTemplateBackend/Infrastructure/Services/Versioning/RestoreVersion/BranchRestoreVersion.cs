using Application.Common.Interfaces.Services.Versioning.IRestoreVersion;
using Application.Common.Models.MongoModels;

namespace Infrastructure.Services.Versioning.RestoreVersion
{
    public class BranchRestoreVersion : IBranchRestoreVersion
    {
        /*
        private readonly ILogger<BranchRestoreVersion> _logger;
        private readonly IVersioningService _versioningService;
        private readonly ISender _sender;

        public BranchRestoreVersion(ILogger<BranchRestoreVersion> logger,
                                             IVersioningService versioningService,
                                             ISender sender)
        {
            _logger = logger;
            _versioningService = versioningService;
            _sender = sender;
        }
        public async Task RestoreVersionAsync(VersionModel version)
        {
            BranchVersioningDTO branchVersioningDTOOld = JsonConvert.DeserializeObject<BranchVersioningDTO>(version.OldEntity)!;
            BranchVersioningDTO branchVersioningDTONew = JsonConvert.DeserializeObject<BranchVersioningDTO>(version.NewEntity)!;
            if (version.ChangeType == (int)VersionChangeType.Deleted)
            {
                CreateBranchCommand command = new CreateBranchCommand
                {
                    AggregatorEntityUniqueIdentifier = Guid.Parse(version.AggregatorEntityUniqueIdentifier),
                    Code = branchVersioningDTOOld.Code,
                    Name = branchVersioningDTOOld.Name,
                    ParentId = branchVersioningDTOOld.ParentBranchId != null ? Guid.Parse(branchVersioningDTOOld.ParentBranchId) : null,
                    IsVersionedCommand = true,
                    RollbackedToVersionId = version._id// determine the version that we restore the entity from
                };
                await _sender.Send(command);
            }
            else if (version.ChangeType == (int)VersionChangeType.Added)
            {
                DeleteBranchCommand command = new DeleteBranchCommand
                {
                    BranchId = branchVersioningDTONew.Id,
                    IsVersionedCommand = true,
                    RollbackedToVersionId = version._id
                };
                await _sender.Send(command);
            }
            else
            {
                UpdateBranchCommand command = new UpdateBranchCommand
                {
                    BranchId = Guid.Parse(version.AggregatorEntityUniqueIdentifier),
                    Code = branchVersioningDTOOld.Code,
                    Name = branchVersioningDTOOld.Name,
                    ParentId = branchVersioningDTOOld.ParentBranchId != null ? Guid.Parse(branchVersioningDTOOld.ParentBranchId) : null,
                    IsVersionedCommand = true,
                    RollbackedToVersionId = version._id
                };
                await _sender.Send(command);
            }
        }
        */
        public Task RestoreVersionAsync(VersionModel version)
        {
            throw new NotImplementedException();
        }
    }
}
