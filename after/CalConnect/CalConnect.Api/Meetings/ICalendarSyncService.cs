namespace CalConnect.Api.Meetings;

public interface ICalendarSyncService
{
    Task SyncMeetingToExternalCalendars(Meeting meeting);
}

public class CalendarSyncService : ICalendarSyncService
{
    public Task SyncMeetingToExternalCalendars(Meeting meeting)
    {
        return Task.CompletedTask;
    }
}

public class LoggingCalendarSyncService(
    ICalendarSyncService decorated,
    ILogger<LoggingCalendarSyncService> logger) : ICalendarSyncService
{
    public Task SyncMeetingToExternalCalendars(Meeting meeting)
    {
        logger.LogInformation("Syncing meeting {MeetingId}", meeting.Id);

        return decorated.SyncMeetingToExternalCalendars(meeting);
    }
}
