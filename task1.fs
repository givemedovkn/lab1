//Сформировать список из длин вводимых строк
open System
//Функция поиска длины строки
let searchLength i : int =
        printf "Введите строку: "
        let str = Console.ReadLine()
        let len = str.Length //определяется длина строки
        len

//Функция проверки натурального числа
let checkNum num : int =
    if num < 0 
    then 0
    else 1
    
[<EntryPoint>]
let main args = 
    printf "Введите количество вводимых строк: "
    let n = int(Console.ReadLine())
    if (checkNum n) = 0
    then printfn "Введено некорректное число"
    else
        let listLen = [ for i in 1..n -> searchLength i] //вставляет длину строки в список n раз
        printfn "Список длин вводимых строк: "
        printf "%A " listLen
    0