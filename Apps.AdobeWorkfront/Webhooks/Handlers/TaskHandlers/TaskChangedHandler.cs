using Apps.AdobeWorkfront.Models.Dtos;
using Apps.AdobeWorkfront.Models.Requests;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;

namespace Apps.AdobeWorkfront.Webhooks.Handlers.TaskHandlers;

public class TaskChangedHandler(
    InvocationContext invocationContext,
    [WebhookParameter] TaskOptionalRequest task,
    [WebhookParameter] ProjectOptionalRequest project) : BaseWebhookHandler(invocationContext)
{
    protected override string ObjectCode => "TASK";
    protected override string EventType => "UPDATE";
    protected override string? ObjectId => task.TaskId;
    protected override List<FilterDto> Filters => ProjectFilter(project.ProjectId);
}