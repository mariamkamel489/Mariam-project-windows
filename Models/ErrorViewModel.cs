namespace TrainingCenterMVC.Models
{
    /// <summary>
    /// Error view model used by the shared Error page.
    /// </summary>
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
