namespace Asp.netCoreCurdCansumAPI.Models
{
    public class ApiResponse
    {
        public bool IsCompleted { get; set; }
        public bool IsCompletedSuccessfully { get; set; }
        public bool IsFaulted { get; set; }
        public bool IsCanceled { get; set; }
        public Student Result { get; set; }
    }

}
