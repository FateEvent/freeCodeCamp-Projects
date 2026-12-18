class Program
{
	public static bool start_with_vowel(string str)
	{
		// https://reactgo.com/c-sharp-get-first-character-string
		char lowerChar = char.ToLower((char)str[0]);
		return (lowerChar == 'a' || lowerChar == 'e' || lowerChar == 'i' || lowerChar == 'o' || lowerChar == 'u');
	}

	public static void Main(string[] args)
	{
		Creature hero = new Creature("hero");
		Creature monster = new Creature("monster");

		do
		{
			hero.attack(monster);
			monster.attack(hero);
		} while (hero.Health > 0 && monster.Health > 0);
	}

	// https://bpesquet.developpez.com/tutoriels/csharp/programmation-orientee-objet-csharp/?page=complements-sur-l-ecriture-de-classes
	public class Creature
	{
		private string name;
		private Random random = new Random();
		private int health = 20;

		public Creature(string name)
		{
			this.name = name;
			// https://github.com/dotnet/csharplang/discussions/1409
			Console.WriteLine($"{(start_with_vowel(this.name) ? "An" : "A")} {name} was born!");
		}

		public void is_hit(int hit)
		{
			health -= hit;
			if (health < 0)
				health = 0;
			Console.Write($"The {name} is hit and loses {hit} {(hit != 1 ? "points" : "point")} of life! ");
			if (health <= 0)
			{
				Console.WriteLine($"The {name} has been defeated!");
			}
			else
			{
				Console.WriteLine($"The {name} has {health} {(health != 1 ? "points" : "point")} of life remaining.");
			}
		}

		public void attack(Creature enemy)
		{
			int hit = random.Next(1, 11);
			Console.WriteLine($"The {name} attacks and inflicts damage to the {enemy.Name}!");
			enemy.is_hit(hit);
		}

		public string Name
		{
			get { return name; }
		}

		public int Health
		{
			get { return health; }
		}
	}
}
