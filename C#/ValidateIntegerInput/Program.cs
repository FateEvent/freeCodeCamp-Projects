string?	readResult;
bool	validEntry = false;
int		numericValue = 0;
bool	validNumber = false;

Console.WriteLine("Enter an integer value between 5 and 10");
do {

	readResult = Console.ReadLine();
	if (readResult != null) {

		validNumber = int.TryParse(readResult, out numericValue);
		if (validNumber) {

			if (numericValue >= 5 && numericValue <= 10) {

				validEntry = true;
			} else {

				Console.WriteLine($"You entered {numericValue}. Please enter a number between 5 and 10.");
			}
		} else {

			Console.WriteLine("Sorry, you entered an invalid number, please try again");
		}
	}
} while (validEntry == false);
Console.WriteLine($"Your input value ({numericValue}) has been accepted.");