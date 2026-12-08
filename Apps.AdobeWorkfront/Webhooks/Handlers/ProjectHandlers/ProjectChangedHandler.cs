using Apps.AdobeWorkfront.Models.Requests;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;

namespace Apps.AdobeWorkfront.Webhooks.Handlers.ProjectHandlers;

public class ProjectChangedHandler(InvocationContext invocationContext, [WebhookParameter] ProjectOptionalRequest project)
    : BaseWebhookHandler(invocationContext)
{
    protected override string ObjectCode => "PROJ";
    protected override string EventType => "UPDATE";
    protected override string? ObjectId => project.ProjectId;
}