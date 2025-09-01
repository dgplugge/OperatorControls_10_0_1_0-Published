module Test2FcsFile

open System
open System.IO

let fcsfile = @"M:\FlowRoot\Data\H64779500002_01-JUN-2017_14!29_ParkJY_R00698\060117001.fcs"

type fcsStreamClass (fcsfile : string) =
    member me.sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))

type fcsHeaderClass (fcsfile : string) =

    let fix = 58

    member me.fcsfilename = fcsfile
    member me.sr with get() = new System.IO.BinaryReader(System.IO.File.Open(me.fcsfilename, System.IO.FileMode.Open))
    //let sr = new System.IO.StreamReader(fcsfile)
//    let sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
    
    member me.byteBuffer with get () = me.sr.ReadBytes(fix)
    
    member me.version = System.Text.Encoding.Default.GetString(me.byteBuffer.[0..5])
    //let version = System.String.Concat(charBuffer.[0..5])
    //let textStart = System.Convert.ToInt32(System.String.Concat(charBuffer.[10..17]))
    //let textEnd = System.Convert.ToInt32(System.String.Concat(charBuffer.[18..25]))
    member me.textStart = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(me.byteBuffer.[10..17]))
    member me.textEnd = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(me.byteBuffer.[18..25]))
    
    member me.dataStart = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(me.byteBuffer.[26..33]))
    member me.dataEnd = System.Convert.ToInt64(System.Text.Encoding.Default.GetString(me.byteBuffer.[34..41]))
    
    member me.headlen = System.Convert.ToInt32(me.textEnd - me.textStart) + 1
    //let bbb = Array.create bbblen '\x00'
    //let bcnt = sr.ReadBlock(bbb, 0, bbblen)

    member me.bytehead = 
        let stat = me.sr.BaseStream.Seek(me.textStart, System.IO.SeekOrigin.Begin)
        me.sr.ReadBytes(me.headlen) 

    member me.head = System.Text.Encoding.Default.GetString(me.bytehead)

    member me.createHash (str : string) =
        let sep = str.[0]
        let headerArray = System.String.Concat(str.[1..]).Split(sep)
        let dic = System.Collections.Generic.Dictionary<string,string>()
        headerArray
        |> Seq.pairwise
        |> Seq.iteri( fun i (a,b)-> if i % 2 = 0 then dic.Add(a,b))
        dic    

    member me.headHash with get() = me.createHash(me.head)

type fcsDataClass (fcsfile : string) =

    let bytsize = 2
    let bitsize = bytsize * 8

    let mutable lo = int16(300)
    let mutable hi = int16(700)
    let mutable lo32 = int32(300)
    let mutable hi32 = int32(700)

    //let line = match System.IO.StreamReader.Null  with
    //       | null -> None
    //       | line -> Some line

    member me.fcsfilename = fcsfile
    member me.sr with get() =  new System.IO.BinaryReader(System.IO.File.Open(me.fcsfilename, System.IO.FileMode.Open))

    member me.header : fcsHeaderClass = fcsHeaderClass(fcsfile)
    member me.dataStart = if me.header.dataStart =int64(0) then int64(me.header.headHash.["$BEGINDATA"]) else me.header.dataStart 
    member me.dataEnd = if me.header.dataEnd =int64(0) then int64(me.header.headHash.["$ENDDATA"]) else me.header.dataEnd 

    member me.dataLen = System.Convert.ToInt32(me.dataEnd - me.dataStart) + 1

    member me.realData = 
        let stat = me.sr.BaseStream.Seek(me.dataStart, System.IO.SeekOrigin.Begin)
        try
            printfn "Reading Data"
            me.sr.ReadBytes(me.dataLen)
        with
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); System.BitConverter.GetBytes(-1)

    member me.total = int32(me.header.headHash.["$TOT"])
    member me.parCnt = int32(me.header.headHash.["$PAR"])

    member me.eveTot = (me.dataLen/bytsize)/me.parCnt

    member me.twoDataArray = 
        try
            Array2D.init  me.parCnt me.eveTot (fun i j -> (int16 (me.realData.[(j * (me.parCnt*2)) + (i*2)]) <<< 8) ||| 
                                                           int16 (me.realData.[(j * (me.parCnt*2)) + (i*2) + 1])) 
        with
            | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s" (ex.Message); Array2D.init me.parCnt me.eveTot (fun x y -> (int16(x*y)))
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init me.parCnt me.eveTot (fun x y -> (int16(x*y)))

    member me.oneDataArray = 
        try
            Array2D.init  me.parCnt me.eveTot (fun i j -> (int32 (me.realData.[(j * (me.parCnt*4)) + (i*4)]) <<< 24) ||| 
                                                          (int32 (me.realData.[(j * (me.parCnt*4)) + (i*4)]) <<< 16) |||
                                                          (int32 (me.realData.[(j * (me.parCnt*4)) + (i*4)]) <<< 8) |||
                                                           int32 (me.realData.[(j * (me.parCnt*4)) + (i*4) + 1])) 
        with
            | :? System.IndexOutOfRangeException as ex -> printfn "Exception! %s" (ex.Message); Array2D.init me.parCnt me.eveTot (fun x y -> (int32(x*y)))
            | :? System.IO.IOException as ex -> printfn "Exception! %s " (ex.Message); Array2D.init me.parCnt me.eveTot (fun x y -> (int32(x*y)))

    member me.dataCnt = me.oneDataArray.Length

    member me.SetLow low = lo <- int16(low)
    member me.SetHigh high = hi <- int16(high)

    member me.dataArray = me.oneDataArray

    member me.CellCount = me.total

    member me.parameterCount = me.parCnt

    member me.dataCount = me.dataCnt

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
        |> Seq.mapi (fun i x -> x > lo32 && x < hi32, i)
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
        
