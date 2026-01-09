using Quartz.Impl;
using Quartz;
using static Quartz.Logging.OperationName;

public class Program
{
    public void Start(DateTime date)

    {

        IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
        scheduler.Start();
        IJobDetail job = JobBuilder.Create<Job>().Build();
        ITrigger trigger = TriggerBuilder.Create()
         .WithIdentity("IDGJob", "IDG")
           .StartAt(date)
           .WithPriority(1)
           .Build();
        scheduler.ScheduleJob(job, trigger);

    }

}