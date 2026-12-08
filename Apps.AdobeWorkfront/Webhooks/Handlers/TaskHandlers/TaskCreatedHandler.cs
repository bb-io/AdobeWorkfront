using Apps.AdobeWorkfront.Models.Dtos;
using Apps.AdobeWorkfront.Models.Requests;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;

namespace Apps.AdobeWorkfront.Webhooks.Handlers.TaskHandlers;

public class TaskCreatedHandler(InvocationContext invocationContext, [WebhookParameter] ProjectOptionalRequest project) 
    : BaseWebhookHandler(invocationContext)
{
    protected override string ObjectCode => "TASK";
    protected override string EventType => "CREATE";
    protected override List<FilterDto> Filters => ProjectFilter(project.ProjectId);
}