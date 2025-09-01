module FsFcsFileOpt

open System
open System.IO

let fcsfile = @"C:\FCSRun\R00001\020912002.fcs"

type Matrix<'T>(N: int, M: int) =
    let internalArray = Array2D.zeroCreate<'T> N M

    member this.Item
        with get(a: int, b: int) = internalArray[a, b]
        and set(a: int, b: int) (value:'T) = internalArray[a, b] <- value

    member this.GetSlice(rowStart: int option, rowFinish : int option, colStart: int option, colFinish : int option) =
        let rowStart =
            match rowStart with
            | Some(v) -> v
            | None -> 0
        let rowFinish =
            match rowFinish with
            | Some(v) -> v
            | None -> internalArray.GetLength(0) - 1
        let colStart =
            match colStart with
            | Some(v) -> v
            | None -> 0
        let colFinish =
            match colFinish with
            | Some(v) -> v
            | None -> internalArray.GetLength(1) - 1
        internalArray[rowStart..rowFinish, colStart..colFinish]

    member this.GetSlice(row: int, colStart: int option, colFinish: int option) =
        let colStart =
            match colStart with
            | Some(v) -> v
            | None -> 0
        let colFinish =
            match colFinish with
            | Some(v) -> v
            | None -> internalArray.GetLength(1) - 1
        internalArray[row, colStart..colFinish]

    member this.GetSlice(rowStart: int option, rowFinish: int option, col: int) =
        let rowStart =
            match rowStart with
            | Some(v) -> v
            | None -> 0
        let rowFinish =
            match rowFinish with
            | Some(v) -> v
            | None -> internalArray.GetLength(0) - 1
        internalArray[rowStart..rowFinish, col]


type fcsHeaderClass (fcsfile : string) =

    let fix = 58
    let byteBuffer = 
        try
            use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
            let info = sr.ReadBytes(fix)
            info
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    let version = System.Text.Encoding.Default.GetString(byteBuffer.[0..5])
    let mVerNum = System.Convert.ToSingle(System.Text.Encoding.Default.GetString(byteBuffer.[3..5]))
    let textStart = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[10..17]))
    let textEnd = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[18..25]))
    
    let mdataStart = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[26..33]))
    let mdataEnd = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(byteBuffer.[34..41]))
    
    let headlen = System.Convert.ToInt32(textEnd - textStart) + 1
    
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

    let mheadHash = createHash(head)

    let mStartData = if (mVerNum = float32(2.0)) then mdataStart else System.Convert.ToInt64(mheadHash.["$BEGINDATA"])
    let mEndData = if (mVerNum = float32(2.0)) then mdataEnd else System.Convert.ToInt64(mheadHash.["$ENDDATA"])

    member me.VerNum = mVerNum
    member me.headHash = mheadHash
    member me.dataStart = mStartData
    member me.dataEnd = mEndData

type fcsDataClass1 (fcsfile : string) =

    let header : fcsHeaderClass = fcsHeaderClass(fcsfile)
    let dataStart = header.dataStart
    let dataEnd = header.dataEnd

    let bytsize = 2
    let bitsize = bytsize * 8

    let dataLen = System.Convert.ToInt32(dataEnd - dataStart) + 1
    let numBytesInFile = System.Convert.ToInt32(dataEnd - dataStart) + 1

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

    let total = int32(header.headHash.["$TOT"])
    let parCnt = int32(header.headHash.["$PAR"])
    let dataReso = int32(header.headHash.["$P1R"])
    let bytCnt = int32(header.headHash.["$P1B"]) / 8

    let eveTot = (dataLen/bytCnt)/parCnt

    let floatList   = BitConverter.ToSingle(realData,0)

    let ByteValue32 cellIndex = 
        let barr = realData.[cellIndex .. cellIndex+3]
        let ordarr = [| barr.[3]; barr.[2]; barr.[1]; barr.[0] |]
        BitConverter.ToSingle(ordarr,0)
               
    let ByteValues32 indices = 
        let values = Array.map ByteValue32 indices
        values

    let ByteValue16 cellIndex = 
        let ordarr = [| realData.[cellIndex+1]; realData.[cellIndex] |]
        let tmp = BitConverter.ToInt16(ordarr,0)
        Convert.ToSingle(tmp)
               
    let ByteValues16 indices = 
        let values = Array.map ByteValue16 indices
        values

    let lastindex = float(dataEnd) - 3.0

    let mSingleArray = 
        if (header.VerNum = float32(2.0)) 
        then  
            let mDataRange = [| for i in int32(0) .. 2 .. int32((total*2*parCnt)-1) -> i |]
            ByteValues16 mDataRange
        else 
            let mDataRange = [| for i in int32(0) .. 4 .. int32((total*4*parCnt)-3) -> i |]
            ByteValues32 mDataRange

    let j = 100

    let readValue32 (reader:BinaryReader) cellIndex = 
        reader.BaseStream.Seek(int32 (cellIndex), SeekOrigin.Begin) |> ignore
        let barr = reader.ReadBytes(4)
        let ordarr = [| barr.[3]; barr.[2]; barr.[1]; barr.[0] |]
        BitConverter.ToSingle(ordarr,0)
               
    let readValues32 indices fileName = 
        use reader = new BinaryReader(File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
        let values = Array.map (readValue32 reader) indices
        values

    let readValue16 (reader:BinaryReader) cellIndex = 
        reader.BaseStream.Seek(int32 (cellIndex), SeekOrigin.Begin) |> ignore
        let barr = reader.ReadBytes(2)
        let ordarr = [| barr.[1]; barr.[0] |]
        let tmp = BitConverter.ToInt16(ordarr,0)
        Convert.ToSingle(tmp)
               
    let readValues16 indices fileName = 
        use reader = new BinaryReader(File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
        let values = Array.map (readValue16 reader) indices
        values

//    let mSingleArray2 = 
//        if (header.VerNum = float32(2.0)) 
//        then  
//            let mDataRange = [| for i in int32(dataStart) .. 2 .. int32(lastindex) -> i |]
//            readValues16 mDataRange fcsfile
//        else 
//            let mDataRange = [| for i in int32(dataStart) .. 4 .. int32(lastindex) -> i |]
//            readValues32 mDataRange fcsfile

    let test = 1

//    let MatrixArray = Array2D.init parCnt total 

    let VectorToMatrix x y =
        let matrix = new Matrix<float>(x, y)
        let loops = mSingleArray.Length-1
        for idx in 0 .. loops do
            let col = int(idx / x )
            let row = int(idx % x)
            matrix.[row, col] <- float(mSingleArray.[idx])
        matrix

    let mMatrixArray = VectorToMatrix parCnt total

    //        Array2D.mapi(fun rowi coli SingleArray((rowi*parCnt)+(coli%parCnt))) -> (rowi, coli)fcsfile

//    let MatrixArray = Array2D.mapi(fun rowi coli SingleArray((rowi*parCnt)+(coli%parCnt))) -> (rowi, coli)fcsfile
    let k = 100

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

    member me.SingleArray = mSingleArray


    member me.Matrix = 
        let dat = Array2D.create parCnt total (fun r c -> single(1.0))
        let loops = mSingleArray.Length-1
        for idx in 0 .. loops do
            let col = int(idx / parCnt )
            let row = int(idx % parCnt)
            dat.[row, col] <- dat.[row, col] 
        dat

    member me.MatrixArray = mMatrixArray
    //    for index 0 to SingleArray.length - 1 do
    //            MatrixArray.[1,2] <- SingleArray.[index]

    member me.Parameter c = mMatrixArray[c,*]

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
        
