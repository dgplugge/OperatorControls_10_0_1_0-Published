module FcsFileClass

type FcsFile(fileSpec : string) =
    
    let bs = System.IO.File.Open(fileSpec, System.IO.FileMode.Open)
    let sr = new System.IO.BinaryReader(bs)

    let dataStart = 3072L
    let dataEnd = 10821691L
    let parCnt = 10
    let bytsize = 2
    let bitsize = bytsize * 8

    let dataLen = System.Convert.ToInt32(dataEnd - dataStart) + 1

    let mutable lo = int16(300)
    let mutable hi = int16(700)

    let realData = 
        let stat = sr.BaseStream.Seek(dataStart, System.IO.SeekOrigin.Begin)
        try
            printfn "Reading Data"
            sr.ReadBytes(dataLen)
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    member x.SetLow low = lo <- int16(low)
    member x.SetHigh high = hi <- int16(high)
    member x.eveTot = (dataLen/bytsize)/parCnt

    member x.dataArray = 
        try
            let bitsize = 16
            Array2D.init  10 x.eveTot (fun i j -> (int16 (realData.[j * 16 + i*2]) <<< 8) ||| int16 (realData.[j * 16 + i*2 + 1])) 
        with
            | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init parCnt x.eveTot (fun x y -> (int16(x*y)))
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init parCnt x.eveTot (fun x y -> (int16(x*y)))

    member x.dataCopy = x.dataArray

    member x.Par =
        x.dataArray.[0..0,0..] 

    member x.eventCount =
        x.dataArray.GetLength(0)

    member x.parCount =
        x.dataArray.GetLength(1)

    member x.flatten (dataArray:'a[,]) = dataArray |> Seq.cast<'a>

    member x.getRow r (dataArray:_[,]) =
        x.flatten dataArray.[*,r..r] |> Seq.toArray  

    member x.getColumn c (dataArray:_[,]) =
        x.flatten dataArray.[c..c,*] |> Seq.toArray

    member x.getPar c  =
        x.flatten x.dataArray.[c..c,*] |> Seq.toArray

    member x.gatePar c =
        x.flatten x.dataArray.[c..c,*] 
        |> Seq.mapi (fun i x -> x > lo && x < hi, i)
        |> Seq.toArray

    member x.gateIdx c =
        [| for i in 0..x.dataArray.Length-1 do 
            if (x.dataArray.[c,i] > lo && x.dataArray.[c,i] < hi) then yield x.dataArray.[*,i..i]|]
        |> Seq.toArray

    member x.gateTest c =
        [| for i in 0..10 do 
            if (x.dataArray.[c,i] > lo && x.dataArray.[c,i] < hi) then yield x.dataArray.[*,i..i]|]

    member x.gateIndices c (data:_[,]) =
        [| for i in 0..data.[c..c,*].Length-1 do 
            if (data.[c,i] > lo && data.[c,i] < hi) then yield i|]

    member x.gateIndicestest c (data:_[,]) =
        [| for i in 0..10 do 
            if (data.[c,i] > lo && data.[c,i] < hi) then yield i|]

    member x.gateTally c =
        x.flatten x.dataArray.[c..c,*] 
        |> Seq.mapi (fun i x -> x > lo && x < hi, i)
        |> Seq.toArray
    
    member x.pickRows indices (dataArray:'a[,]) =
        [| for idx in indices do
               yield dataArray.[*, idx..idx]    
            |]                

                        
type FcsFile2(fileSpec : string) =
    
    let bs = System.IO.File.Open(fileSpec, System.IO.FileMode.Open)
    let sr = new System.IO.BinaryReader(bs)

    member x.dataStart = 3072L
    member x.dataEnd = 10821691L
    member x.parCnt = 10
    member x.dataLen = System.Convert.ToInt32(x.dataEnd - x.dataStart) + 1

    member x.realData = 
        let stat = sr.BaseStream.Seek(x.dataStart, System.IO.SeekOrigin.Begin)
        try
            printfn "Reading Data"
            sr.ReadBytes(x.dataLen)
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    member x.dataArray = 
        try
            Array2D.init x.parCnt (x.realData.Length/16) (fun i j -> (int16 (x.realData.[j * 16 + i*2]) <<< 8) ||| int16 (x.realData.[j * 16 + i*2 + 1])) 
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init 8 (x.realData.Length/16) (fun x y -> int16(0))


