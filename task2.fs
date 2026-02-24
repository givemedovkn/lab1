//Найти сумму чётных цифр натурального числа

open System

//Рекурсивная функция поиска суммы четных цифр числа
let rec searchSumm num : int =
        if num <= 0
        then 0
        else 
            if num%2 = 0  //проверяем последнюю цифру числа на чётность
            then num%10 + searchSumm (num/10)
            else searchSumm (num/10)
    
//Функция проверки натурального числа
let checkNum num : int =
    if num < 0 
    then 0
    else 1

[<EntryPoint>]
let main args = 
    printf "Введите натуральное число: "
    let num = int(Console.ReadLine())
    if (checkNum num) = 0 //проверяется на натуральность числа
    then printfn "Введено некорректное значение"
    else
        printfn "Сумма четных чисел числа = %i " (searchSumm num)
    0

