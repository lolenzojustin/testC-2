// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
int number = 10;
int studentAge = 15;
int _studentAge = 16;

double double1 = 10.5;
decimal decimal1 = 19.5M;
float float1 = 17.9f;

int age;
var age1 = 10;

var num1 = 10;
var num2 = 3;
var result1 = 10 + 3;
var result2 = 10 - 3;
var result3 = 10 * 3;
var result4 = 10 / 3;
var result5 = 10 % 3;
//Console.WriteLine("this is the comment");
//num1--; 
//num2++; 
//num1 += 10; // num1 = num1 +10;
var check1 = num1 == num2;
var check2 = num1 != num2;

var check3 = 9 > 3 && 9 % 3 == 0;
var check4 = 9 > 5 && 9 % 5 == 0;
var check5 = 9 > 5 || 9 % 5 == 0;

// ép kiểu ngầm định
int intValue = 10;
long longValue = intValue;

// ép kiểu tường minh
long longValue1 = 10;
int inValue1 = (int)longValue1;
Console.ReadKey();