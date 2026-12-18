string?		readResult;
string		purged;
bool		validEntry = false;
string[]	options = { "administrator", "manager", "user" };

Console.WriteLine("Enter your role name (Administrator, Manager, or User)");
do {

	readResult = Console.ReadLine().Trim();
	purged = readResult.ToLower();
	if (readResult != null) {

		if (options.Contains(purged)) {

			validEntry = true;
		} else {

			Console.WriteLine($"The role name that you entered, \"{readResult}\" is not valid. Enter your role name (Administrator, Manager, or User)");
		}
	}
} while (validEntry == false);
Console.WriteLine($"Your input value ({readResult}) has been accepted.");