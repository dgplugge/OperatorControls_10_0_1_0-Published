module FsFcsFile

open System
open System.IO

let fcsfile = @"C:\FCSRun\R00001\020912002.fcs"

type fcsHeaderClass (fcsfile : string) =
    //let sr = new System.IO.StreamReader(fcsfile)

    let fix = 58
    let byteBuffer = 
        try
            use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
            let info = sr.ReadBytes(fix)
            info
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    let version = System.Text.Encoding.Default.GetString(byteBuffer.[0..5])
    //let version = System.String.Concat(charBuffer.[0..5])
    //let textStart = System.Convert.ToInt32(System.String.Concat(charBuffer.[10..17]))
    //let textEnd = System.Convert.ToInt32(System.String.Concat(charBuffer.[18..25]))
    let textStart = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[10..17]))
    let textEnd = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[18..25]))
    
    let mdataStart = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[26..33]))
    let mdataEnd = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[34..41]))
    
    let headlen = System.Convert.ToInt32(textEnd - textStart) + 1
    //let bbb = Array.create bbblen '\x00'
    //let bcnt = sr.ReadBlock(bbb, 0, bbblen)
    
    let bytehead = 
        try
            use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
            let stat = sr.BaseStream.Seek(textStart, System.IO.SeekOrigin.Begin)
            printfn "Reading Data"
            let info = sr.ReadBytes(headlen)
            info
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    let head = System.Text.Encoding.Default.GetString(bytehead)

    let createHash (str : string) =
        let sep = str.[0]
        let headerArray = System.String.Concat(str.[1..]).Split(sep)
        let dic = System.Collections.Generic.Dictionary<string,string>()
        headerArray
        |> Seq.pairwise
        |> Seq.iteri( fun i (a,b)-> if i % 2 = 0 then dic.Add(a,b))
        dic    

    member me.headHash = createHash(head)
    member me.dataStart = mdataStart
    member me.dataEnd = mdataEnd

type fcsDataClass (fcsfile : string) =

    let header : fcsHeaderClass = fcsHeaderClass(fcsfile)
    let dataStart = header.dataStart
    let dataEnd = header.dataEnd

    let bytsize = 2
    let bitsize = bytsize * 8

    let dataLen = System.Convert.ToInt32(dataEnd - dataStart) + 1

    let mutable lo = int16(300)
    let mutable hi = int16(700)

    let realData = 
        try
            use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
            let stat = sr.BaseStream.Seek(dataStart, System.IO.SeekOrigin.Begin)
            printfn "Reading Data"
            let info = sr.ReadBytes(dataLen)
            info
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    member me.total = int32(header.headHash.["$TOT"])
    member me.parCnt = int32(header.headHash.["$PAR"])

    member me.SetLow low = lo <- int16(low)
    member me.SetHigh high = hi <- int16(high)
    member me.eveTot = (dataLen/bytsize)/me.parCnt

    member me.dataArray = 
        try
            let bitsize = 16
            Array2D.init  10 me.eveTot (fun i j -> (int16 (realData.[j * 16 + i*2]) <<< 8) ||| int16 (realData.[j * 16 + i*2 + 1])) 
        with
            | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init me.parCnt me.eveTot (fun x y -> (int16(x*y)))
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init me.parCnt me.eveTot (fun x y -> (int16(x*y)))

    member me.Par =
        me.dataArray.[0..0,0..] 

    member me.flatten (dataArray:'a[,]) = dataArray |> Seq.cast<'a>

    member me.getRow r (dataArray:_[,]) =
        me.flatten dataArray.[*,r..r] |> Seq.toArray  

    member me.getColumn c (dataArray:_[,]) =
        me.flatten dataArray.[*,c..c] |> Seq.toArray

    member me.getPar c  =
        me.flatten me.dataArray.[c..c,*] |> Seq.toArray

    member me.gatePar c =
        me.flatten me.dataArray.[c..c,*] 
        |> Seq.mapi (fun i x -> x > lo && x < hi, i)
        |> Seq.toArray
            

type fcsDataClass1 (fcsfile : string) =

//    let sr : fcsStreamClass = fcsStreamClass(fcsfile)
    let header : fcsHeaderClass = fcsHeaderClass(fcsfile)
    let dataStart = header.dataStart
    let dataEnd = header.dataEnd
//    let bs = System.IO.File.Open(fcsfile, System.IO.FileMode.Open)
//    let sr = new System.IO.BinaryReader(bs)

    let bytsize = 2
    let bitsize = bytsize * 8

    let dataLen = System.Convert.ToInt32(dataEnd - dataStart) + 1
    let numBytesInFile = System.Convert.ToInt32(dataEnd - dataStart) + 1

    let mutable lo = int16(300)
    let mutable hi = int16(700)
    //let buffer: byte[] = 
    //    try
    //        use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
    //        let stat = sr.BaseStream.Seek(dataStart, System.IO.SeekOrigin.Begin)
    //        printfn "Reading Data"
    //        let info = sr.ReadBytes(dataLen)
    //        info
    //    with
    //        | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    //let container = new ResizeArray<int32>() //maintain same type in pattern match
    //let add sz c = 
    //    let typeBuffer = numBytesInFile/sz |> Array.zeroCreate
    //    let stream = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
    //    let stat = stream.BaseStream.Seek(dataStart, System.IO.SeekOrigin.Begin)
    //    let buffer = numBytesInFile |> Array.zeroCreate
    //    while stream.BaseStream.Position < stream.BaseStream.Length do
    //        stream.BaseStream.Read(buffer, 0, numBytesInFile) |> ignore
    //        Buffer.BlockCopy(buffer, 0, typeBuffer, 0, numBytesInFile)
    //        typeBuffer |> Array.chunkBySize 8 |> int32 |>  container.Add
    
    //let matchDatatype (dtype: int) = // Let's read File B
    //    match dtype with
    //    | 0 ->             
    //       add 2 Int16
    //    | 1 -> // Reading int32 from File B
    //       add 4 Int32

    let realData = 
        try
            use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
            let stat = sr.BaseStream.Seek(dataStart, System.IO.SeekOrigin.Begin)
            printfn "Reading Data"
            let info = sr.ReadBytes(dataLen)
            info
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    let total = int32(header.headHash.["$TOT"])
    let parCnt = int32(header.headHash.["$PAR"])
    let dataReso = int32(header.headHash.["$P1R"])
    let bytCnt = int32(header.headHash.["$P1B"]) / 8

    let eveTot = (dataLen/bytsize)/parCnt

    let floatList   = BitConverter.ToSingle(realData,0)

    let readValue (reader:BinaryReader) cellIndex = 
        reader.BaseStream.Seek(int64 (cellIndex*4), SeekOrigin.Begin) |> ignore
        match reader.ReadSingle() with
        | single.MinValue -> None
        | v -> Some(v)
        
    let readValues indices fileName = 
        use reader = new BinaryReader(File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
        let values = Array.map (readValue reader) indices
        values

    let array3 = [| for i in int32(dataStart) .. int32(dataStart)+(int32(10)) -> i |]

    let Results = readValues array3 fcsfile

    let intDataArray = 
        let parval = parCnt
        let totval = eveTot
        if bytCnt = 4 then  
            try
                Array2D.init  parval 1 
                    (fun i j -> (int32 (realData.[(j * (parval*bytCnt)) + (i*bytCnt)]) <<< 24) 
                                 ||| int32 (realData.[(j * (parval*bytCnt)) + (i*bytCnt) + 1] <<< 16)
                                 ||| int32 (realData.[(j * (parval*bytCnt)) + (i*bytCnt) + 2] <<< 8)
                                 ||| int32 (realData.[(j * (parval*bytCnt)) + (i*bytCnt) + 3])
                        ) 
            with
                | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s" (ex.Message); Array2D.init parCnt totval (fun x y -> (int32(x*y)))
                | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init parCnt totval (fun x y -> (int32(x*y)))
            else
            try
                Array2D.init  parval totval (fun i j -> (int32 (realData.[(j * (parval*bytCnt)) + (i*bytCnt)]) <<< 16) ||| int32 (realData.[(j * (parval*bytCnt)) + (i*bytCnt) + 2])) 
            with
                | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s" (ex.Message); Array2D.init parCnt totval (fun x y -> (int32(x*y)))
                | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init parCnt totval (fun x y -> (int32(x*y)))


    let oneDataArray = 
        let parval = parCnt
        let totval = eveTot
        try
            Array2D.init  parval totval (fun i j -> (int16 (realData.[(j * (parval*bytCnt)) + (i*bytCnt)]) <<< 8) ||| int16 (realData.[(j * (parval*bytCnt)) + (i*bytCnt) + 1])) 
        with
            | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s" (ex.Message); Array2D.init parCnt totval (fun x y -> (int16(x*y)))
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init parCnt totval (fun x y -> (int16(x*y)))

    let dataCnt = oneDataArray.Length

    let _flatten2 (dataArray:'a[,]) = dataArray |> Seq.cast<'a>

    let _getColumnX c =_flatten2 oneDataArray.[c..c,*] |> Seq.toArray

    let _arr2 c d = [_getColumnX(c);_getColumnX(d)]

    let _arrayOfSums c d = Array.map2 (fun x y -> x + y) (_getColumnX(c)) (_getColumnX(d))

    let r = System.Random()
    let arr1 = _getColumnX 1
    let arr2 = _getColumnX 2

    let datareso = 1024
    let dispreso = 32
    let bucketsiz = int16(datareso / dispreso)

    member me.Contour = 
        let dat = Array2D.zeroCreate dispreso dispreso
        for idx in 0 .. eveTot-1 do
            let x = int(arr1.[idx] / bucketsiz)
            let y = int(arr2.[idx] / bucketsiz)
            dat.[x, y] <- dat.[x, y] + 1
        dat
        
    member me.Contour2 c d = 
        let arr1 = _getColumnX (c - 1)
        let arr2 = _getColumnX (d - 1)
        let dat = Array2D.zeroCreate dispreso dispreso
        for idx in 0 .. eveTot-1 do
            let x = int(arr1.[idx] / bucketsiz)
            let y = int(arr2.[idx] / bucketsiz)
            dat.[x, y] <- dat.[x, y] + 1
        dat
        
    member me.Sums c d = [_getColumnX(c);_getColumnX(d)]

    member me.SetLow low = lo <- int16(low)
    member me.SetHigh high = hi <- int16(high)

    member me.dataArray = oneDataArray

    member me.CellCount = total

    member me.parameterCount = parCnt

    member me.dataResolution = dataReso

    member me.dataCount = dataCnt

    member me.Par =
        me.dataArray.[0..0,0..] 

    member me.flatten (dataArray:'a[,]) = dataArray |> Seq.cast<'a>

    member me.getRow r (dataArray:_[,]) =
        me.flatten dataArray.[*,r..r] |> Seq.toArray  

    member me.getColumn c (dataArray:_[,]) =
        me.flatten dataArray.[c..c,*] |> Seq.toArray

    member me.getColumnX c =
        me.flatten oneDataArray.[c..c,*] |> Seq.toArray

    member me.getPar (data:'a[,]) c  =
        data.[c..c,*]

    member me.gatePar c (dataArray:'a[,]) =
        me.flatten me.dataArray.[c..c,*] 
        |> Seq.mapi (fun i x -> x > lo && x < hi, i)
        |> Seq.toArray

    member me.gatingColumn c lo hi (dataArray:_[,]) =
        me.flatten dataArray.[c..c,*] 
        |> Seq.mapi (fun i x -> x > lo && x < hi, i) 
        |> Seq.toArray
        |> Array.choose (fun (keep, idx) ->
            if keep then Some idx else None)  
                        
/// Pick only the rows that match the indices.
    member me.pickRows indices (dataArray:'a[,]) =
        [| for idx in indices do
               yield dataArray.[idx..idx, *]    
            |]                

    member me.pickCrRows indices (dataArray:'a[,]) =
        [| for idx in indices do
               yield dataArray.[*, idx..idx]    
            |]                

    member me.NewGateIndices cnt = 
        [| for idx = 0 to cnt-1 do
               yield [|true, idx|]
            |]                
    
    member me.filterIndices lo hi (arr: 'a[]) =
        Array.mapi (fun i x -> x > lo && x < hi, i) arr
        |> Array.choose (fun (keep, idx) ->
            if keep then Some idx else None)  

    member me.filterToTuple lo hi (arr: 'a[]) =
        Array.mapi (fun i x -> x > lo && x < hi, i)

    member me.toArray (arr:_[,]) = 
        Array.init arr.Length (fun i -> arr.[i, 0])
        |> Seq.toArray

    member me.toCrArray (arr:_[,]) = 
        Array.init arr.Length (fun i -> arr.[0, i])
        |> Seq.toArray

    member me.filterOnColumn c lo hi (dataArray:'a[,]) =
        let indices =
            me.toCrArray dataArray.[c..c, *]
            |> me.filterIndices lo hi 
        me.pickCrRows indices dataArray

    member me.pickColumn indices (dataArray:'a[,]) =
        [| for idx in indices do
               yield dataArray.[idx..idx, *]    
            |]                
        
