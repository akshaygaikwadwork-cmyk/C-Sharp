using Quartz;

namespace CroneJob1
{
    public class CJob : IJob
    {
        public Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine(2 + 2);
            return Task.CompletedTask;
        }
    }
}
