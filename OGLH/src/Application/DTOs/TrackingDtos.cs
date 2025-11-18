namespace OGLH.Application.DTOs
{
    public class OfflineEventRequest
    {
        public string EventType { get; set; } = null!;
        public string Payload { get; set; } = null!;
    }

    public class SyncProgressRequest
    {
        public int UserId { get; set; }
        public List<OfflineEventRequest> Events { get; set; } = new();
    }
}