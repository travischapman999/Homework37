namespace Homework37
{
	public class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("before");
			BrewPotion().Wait();
			Console.WriteLine("after");
		}
		async static Task BrewPotion()
		{
			Console.WriteLine("Starting potion brew...");
			await Task.Delay(3000);
			Console.WriteLine("Potion finished!");
		}
	}
}
