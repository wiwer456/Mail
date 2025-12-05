using ConsoleApp2;

public class Program()
{
    static void Main()
    {
        List<MailLetter> letters = new List<MailLetter>();
        
        letters.Add(new MailLetter("Bank", "asd1", true));
        letters.Add(new MailLetter("Bank", "asd2", false));
        letters.Add(new MailLetter("Mfc", "asd3", true));
        letters.Add(new MailLetter("Tax", "asd4", false));
        letters.Add(new MailLetter("isr", "asd5", false));

        foreach (MailLetter letter in letters)
        {
            if(letter.Sender == "Bank")
            {
                Console.WriteLine($"{letter.Sender}\n{letter.Subject}\n{letter.isImportant}\n");
            }
        }
    }
    
    
}