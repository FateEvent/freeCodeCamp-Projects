string[]	myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };
int			periodLocation = -1;

foreach (var myString in myStrings) {

	string	copy = myString;
	do {

		// https://learn.microsoft.com/en-us/dotnet/api/system.string.indexof#system-string-indexof(system-char)
		periodLocation = copy.IndexOf('.');
		// https://learn.microsoft.com/en-us/dotnet/api/system.string.substring
		string	subs = periodLocation > -1 ? copy.Substring(0, periodLocation) : copy.Substring(0);
		// https://learn.microsoft.com/en-us/dotnet/api/system.string.remove
		// https://learn.microsoft.com/en-us/dotnet/api/system.string.trimstart
		copy = periodLocation > -1 ? copy.Remove(0, periodLocation + 1).TrimStart() : "";
		Console.WriteLine($"{subs}");
	} while (periodLocation > -1);
}