using AutoMapper;
using NexusCore.Domain.Entities;
using NexusCore.WebApi.DTOs;

namespace NexusCore.WebApi.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>();

            // Organization
            CreateMap<Organization, OrganizationDto>();
            CreateMap<CreateOrganizationDto, Organization>();
            CreateMap<UpdateOrganizationDto, Organization>();

            // Membership
            CreateMap<Membership, MembershipDto>();
            CreateMap<CreateMembershipDto, Membership>();
            CreateMap<UpdateMembershipDto, Membership>();

            // Project
            CreateMap<Project, ProjectDto>();
            CreateMap<CreateProjectDto, Project>();
            CreateMap<UpdateProjectDto, Project>();

            // TaskItem
            CreateMap<TaskItem, TaskItemDto>();
            CreateMap<CreateTaskItemDto, TaskItem>();
            CreateMap<UpdateTaskItemDto, TaskItem>();

            // Comment
            CreateMap<Comment, CommentDto>();
            CreateMap<CreateCommentDto, Comment>();
            CreateMap<UpdateCommentDto, Comment>();

            // ActivityLog
            CreateMap<ActivityLog, ActivityLogDto>();
            CreateMap<CreateActivityLogDto, ActivityLog>();

            // Attachment
            CreateMap<Attachment, AttachmentDto>();
            CreateMap<CreateAttachmentDto, Attachment>();
            CreateMap<UpdateAttachmentDto, Attachment>();

            // Tag
            CreateMap<Tag, TagDto>();
            CreateMap<CreateTagDto, Tag>();
            CreateMap<UpdateTagDto, Tag>();

            // TaskTag
            CreateMap<TaskTag, TaskTagDto>();
            CreateMap<CreateTaskTagDto, TaskTag>();

            // Notification
            CreateMap<Notification, NotificationDto>();
            CreateMap<CreateNotificationDto, Notification>();
            CreateMap<UpdateNotificationDto, Notification>();

            // Label
            CreateMap<Label, LabelDto>();
            CreateMap<CreateLabelDto, Label>();
            CreateMap<UpdateLabelDto, Label>();

            // ProjectLabel
            CreateMap<ProjectLabel, ProjectLabelDto>();
            CreateMap<CreateProjectLabelDto, ProjectLabel>();

            // TaskLabel
            CreateMap<TaskLabel, TaskLabelDto>();
            CreateMap<CreateTaskLabelDto, TaskLabel>();

            // OrganizationSetting
            CreateMap<OrganizationSetting, OrganizationSettingDto>();
            CreateMap<CreateOrganizationSettingDto, OrganizationSetting>();
            CreateMap<UpdateOrganizationSettingDto, OrganizationSetting>();

            // AuditLog
            CreateMap<AuditLog, AuditLogDto>();
            CreateMap<CreateAuditLogDto, AuditLog>();

            // Milestone
            CreateMap<Milestone, MilestoneDto>();
            CreateMap<CreateMilestoneDto, Milestone>();
            CreateMap<UpdateMilestoneDto, Milestone>();

            // CommentAttachment
            CreateMap<CommentAttachment, CommentAttachmentDto>();
            CreateMap<CreateCommentAttachmentDto, CommentAttachment>();
            CreateMap<UpdateCommentAttachmentDto, CommentAttachment>();
        }
    }
}
