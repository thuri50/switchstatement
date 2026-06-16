








//switch statement
//int day= 2;
//if (day == 1)
//{
//    Console.WriteLine("monday");
//}
//else if(day == 2)
//{
//    Console.WriteLine("tuseday");
//}
//else if(day == 3)
//{
//    Console.WriteLine("wednesday");
//}
//else if(day == 4)
//{
//    Console.WriteLine("thursday");
//}
//else if(day == 5)
//{
//    Console.WriteLine("friday");
//} 
//else if(day == 6)
//{
//    Console.WriteLine("saturday");
//}
//else if(day == 7)
//{
//    Console.WriteLine("sunday");
//}
//else
//{
//    Console.WriteLine("we dont have that day in our calendar");
//}
////switch
//int day = 3;
//switch (day)
//{
//    case 1:
//        Console.WriteLine( "today is monday");
//        break;
//        case 2:
//        Console.WriteLine("today is tuseday");
//        break;
//    case 3:
//        Console.WriteLine("today is wednesday");
//        break;
//        case 4:
//        Console.WriteLine("today is thursday");
//        break;
//    case 5:
//        Console.WriteLine("today is friday");
//        break;
//        case 6:
//        Console.WriteLine("today is saturday");
//        break;
//        case 7:
//        Console.WriteLine("today is sunday");
//        break;
//    default:
//        Console.WriteLine(@" we don't that day in our calendar");
////        break;
//}
//Console.WriteLine("what day of the week are you visiting?");
//int day=Convert.ToInt32(Console.ReadLine());
//switch (day)
//{
//    case 1:
//        Console.WriteLine("today is monday");
//        break;
//    case 2:
//        Console.WriteLine("today is tuseday");
//        break;
//    case 3:
//        Console.WriteLine("today is wednesday");
//        break;
//    case 4:
//        Console.WriteLine("today is thursday");
//        break;
//    case 5:
//        Console.WriteLine("today is friday");
//        break;
//    case 6:
//        Console.WriteLine("today is saturday");
//        break;
//    case 7:
//        Console.WriteLine("today is sunday");
//        break;
//    default:
//        Console.WriteLine(@" we don't that day in our calendar");
//        break;
//}

//Console.WriteLine("which country are you from?");
//string?country=Console.ReadLine();
//switch (country)
//{
//    case "Nigeria":
//        Console.WriteLine("we are accepting students from Nigeria ");
//        break;
//    case "Kenya":
//        Console.WriteLine("we are accept student from Kenya");
//        break;
//    case "Ethiopia":
//        Console.WriteLine("we are accept student from Ethiopia");
//        break;
//    default:
//        Console.WriteLine($"we are not accepting {country} students ");
//        break;
//}
while (true)
{

    Console.WriteLine("what is the capital city of Ethiopia?.please select A,B,C OR D  which is correct");
    Console.WriteLine("A.Abuja");
    Console.WriteLine("B.Newyork");
    Console.WriteLine("C.Addis Ababa");
    Console.WriteLine("D.Nairobi");
    string? answer = Console.ReadLine();
    switch (answer)
    {
        case "A":
        case "B":
        case "D":
            Console.WriteLine("you are incorrect answer");
            break;
        case "C":
            Console.WriteLine("THIS IS CORRECT ANSWER");
            break;
        default:
            Console.WriteLine("please type A,B,C,OR D");
            break;
    }
}