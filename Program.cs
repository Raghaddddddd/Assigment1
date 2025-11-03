//////////////////////////Assigment 1
//write a code to print the days name based on the input of the day number between 1-7 from user (1-satarday 2-sunday...) وذا دخل رقم اصغر من 1 واكبر من 7 اطلعله مسج invalied number  
//if the user enter number less than 0 and greater than 7 =>invalid input 

/*Console.WriteLine("Enter a number between 1 and 7 for the day ");
int num=Convert.ToInt32(Console.ReadLine());
switch(num)
{
    case 1:
        Console.WriteLine("Saturday");
        break;
    case 2:
        Console.WriteLine("Sunday");
        break;
    case 3:
        Console.WriteLine("Monday");
        break;
    case 4:
        Console.WriteLine("Tuesday");
        break;
    case 5:
        Console.WriteLine("Wednesday");
        break;
    case 6:
        Console.WriteLine("Thursday");
        break;
    case 7:
        Console.WriteLine("Friday");
        break;
        default:
    Console.WriteLine("Invalid input");
        break;
}
*/


/////////////////////////Assigment 2
///write a code to print if the month is 31 days or 30 days ar 28 days مثلا دخلت شهر 1 بيطلعلي 31 يوم واذا دخل رقم اكبر من 12 واصغر من 1 يطلعلي invalid number 
///if user enter input greater than 12 or less than 1 =>invalid input 
////// like 
///if(month ==2){
///Consol.write....28days

Console.WriteLine("Enter the number of the month");
int num = Convert.ToInt32(Console.ReadLine());
if (num == 1 || num == 3 || num == 5 || num == 7 || num == 8 || num == 10 || num == 12)
{
    Console.WriteLine("this month is 31 days");
}
else if (num == 4 || num == 6 || num == 9 || num == 11)
{
    Console.WriteLine("this month is 30 days");
}
else if (num == 2)
{
    Console.WriteLine("this month is 28 days");
}
else
{
    Console.WriteLine("invalid input , please enter a number between 1 and 12");
}
