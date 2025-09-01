module Test3FcsFile

open System
open System.IO

let fcsfile = @"C:\FCSRun\R00001\020912002.fcs"

type fcsStreamClass (fcsfile : string) =
    member me.sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))

type fcsHeaderClass (fcsfile : string) =
    //let sr = new System.IO.StreamReader(fcsfile)
//    let sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
    
    let byteBuffer = 
        use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
        let fix = 58
        sr.ReadBytes(fix)
    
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
        use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
        let stat = sr.BaseStream.Seek(textStart, System.IO.SeekOrigin.Begin)
        sr.ReadBytes(headlen) 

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

//    let sr : fcsStreamClass = fcsStreamClass(fcsfile)
    let header : fcsHeaderClass = fcsHeaderClass(fcsfile)

    let dataStart = if header.dataStart > int64(0) then header.dataStart  else int64(header.headHash.["$BEGINDATA"])
    let dataEnd = if header.dataEnd > int64(0) then header.dataEnd  else int64(header.headHash.["$ENDDATA"])

//    let bs = System.IO.File.Open(fcsfile, System.IO.FileMode.Open)
//    let sr = new System.IO.BinaryReader(bs)

    let bytsize = 4
    let bitsize = bytsize * 8

    let dataLen = System.Convert.ToInt32(dataEnd - dataStart) + 1

    let mutable lo = single(300)
    let mutable hi = single(700)

    let realData = 
        use sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
        let stat = sr.BaseStream.Seek(dataStart, System.IO.SeekOrigin.Begin)
        try
            printfn "Reading Data"
            sr.ReadBytes(dataLen)
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    let total = int32(header.headHash.["$TOT"])
    let parCnt = int32(header.headHash.["$PAR"])

    let eveTot = (dataLen/bytsize)/parCnt

    let oneDataArray = 
        let parval = parCnt
        let totval = eveTot
        try
            Array2D.init  parval totval (
                fun i j -> (
                                let dec = System.BitConverter.ToSingle(Array.rev (Array.sub realData ((j * (parval*4)) + (i*4)) 4) ,0)
                                Convert.ToSingle(Math.Log10(Convert.ToDouble(dec)))
                            )
            ) 
        with
            | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s" (ex.Message); Array2D.init parCnt totval (fun x y -> (single(x*y)))
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init parCnt totval (fun x y -> (single(x*y)))

    let dataCnt = oneDataArray.Length

    member me.SetLow low = lo <- single(low)
    member me.SetHigh high = hi <- single(high)

    member me.dataArray = oneDataArray

    member me.CellCount = total

    member me.parameterCount = parCnt

    member me.dataCount = dataCnt

    member me.Par =
        me.dataArray.[0..0,0..] 

    member me.flatten (dataArray:'a[,]) = dataArray |> Seq.cast<'a>

    member me.getRow r (dataArray:_[,]) =
        me.flatten dataArray.[*,r..r] |> Seq.toArray  

    member me.getColumn c (dataArray:_[,]) =
        me.flatten dataArray.[c..c,*] |> Seq.toArray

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
        
