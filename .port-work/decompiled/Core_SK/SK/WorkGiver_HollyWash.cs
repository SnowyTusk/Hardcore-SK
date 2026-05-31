namespace SK;

public class WorkGiver_HollyWash : WorkGiver_HolyWashDoBill
{
	public WorkGiver_HollyWash()
		: base(JobDefOfLocal.HollyWash, ignoreHitPoints: false)
	{
	}
}


