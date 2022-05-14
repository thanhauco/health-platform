public class AuditFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        // Log action start
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Log action end
    }
}