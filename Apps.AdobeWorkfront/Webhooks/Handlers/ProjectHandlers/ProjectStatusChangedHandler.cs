using Apps.AdobeWorkfront.Models.Dtos;
using Apps.AdobeWorkfront.Models.Requests;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;

namespace Apps.AdobeWorkfront.Webhooks.Handlers.ProjectHandlers;

public class ProjectStatusChangedHandler(InvocationContext invocationContext, [WebhookParameter] ProjectOptionalRequest project)
    : BaseWebhookHandler(invocationContext)
{
    protected override string ObjectCode => "PROJ";
    protected override string EventType => "UPDATE";
    protected override string? ObjectId => project.ProjectId;
    protected override List<FilterDto> Filters =>
    [
        new() { FieldName = "status", Comparison = "changed" }
    ];
}