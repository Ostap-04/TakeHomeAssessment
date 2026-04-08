namespace ContactSystem.Client.ViewModels
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public string? Path { get; set; }
        public string? ErrorMessage { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        public bool ShowPath => !string.IsNullOrEmpty(Path);
        public bool ShowErrorMessage => !string.IsNullOrEmpty(ErrorMessage);
    }
}
