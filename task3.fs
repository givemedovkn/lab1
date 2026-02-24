open System

type complexNum = {Real:float; Imag:float} //класс для комплексного числа

//Функция ввода комплесного числа
let inputComp() : complexNum =
    printf "Введите действительную часть числа: "
    let real = float(Console.ReadLine())
    printf "Введите мнимую часть числа: "
    let imag = float(Console.ReadLine())
    {Real=real; Imag=imag} 

//Функция сложения
let add num1 num2 : complexNum =
    let resReal = num1.Real + num2.Real
    let resImag = num1.Imag + num2.Imag
    {Real = resReal; Imag = resImag} //

//Функция вычитания
let sub num1 num2 : complexNum =
    let resReal = num1.Real - num2.Real
    let resImag = num1.Imag - num2.Imag
    {Real = resReal; Imag = resImag} //

//Функция умножения
let mult num1 num2 : complexNum =
    let resReal = (num1.Real * num2.Real) - (num1.Imag * num2.Imag)
    let resImag = (num1.Real * num2.Imag) + (num1.Imag * num2.Real)
    {Real = resReal; Imag = resImag} //

//Функция деления
let div num1 num2 : complexNum =
    let d = num2.Real*num2.Real + num2.Imag*num2.Imag
    let resReal = ((num1.Real * num2.Real) + (num1.Imag * num2.Imag)) / d
    let resImag = ((num1.Imag * num2.Real) - (num1.Real * num2.Imag)) / d
    {Real = resReal; Imag = resImag} //


//Рекурсивная функция возведения в степень
let rec exp (compNum :complexNum) (pow:int) : complexNum =
    if pow = 0 then
        { Real = 1.0; Imag = 0.0 }  //любое число в степени 0 = 1
    else
        mult compNum (exp compNum (pow - 1))
 
    

[<EntryPoint>]
let main _ =
    printfn "Возможные операции: \n1. Сложение \n2. Вычитание \n3. Умножение \n4. Деление \n5. Возведение в степень"
    printf "Введите операцию (1-5): "
    let oper = int(Console.ReadLine())
    if oper = 5 then 
        printfn "Введите комплесное число: "
        let compNum = inputComp()
        printf "Введите степень, в которую хотите возвести число: "
        let pow = int(Console.ReadLine())
        if pow <= 0 
        then
            printfn "Некорректное число!"
        else
            let resNum = exp compNum pow
            printf "Результат возведения в степень %i = %f + %f i" pow resNum.Real resNum.Imag 


    else 
        if (oper > 0 && oper < 5) 
        then
            printfn "Первое комплесное число: "
            let Num1 = inputComp()
            printfn "Второе комплесное число: "
            let Num2 = inputComp()
            let resNum =
                match oper with 
                | 1 -> add Num1 Num2
                | 2 -> sub Num1 Num2
                | 3 -> mult Num1 Num2
                | 4 -> div Num1 Num2
            printf "Результат операции: %f + %f i" resNum.Real resNum.Imag
        
        else 
            printfn "Некорректный ввод!"

    0
