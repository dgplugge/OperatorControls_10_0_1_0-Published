module Test1FcsFile

open System
open System.IO

let fcsfile = @"C:\FCSRun\R00001\020912002.fcs"

type fcsHeaderClass (fcsfile : string) =
    //let sr = new System.IO.StreamReader(fcsfile)
    let sr = new System.IO.BinaryReader(System.IO.File.Open(fcsfile, System.IO.FileMode.Open))
    
    let fix = 58
    let byteBuffer = sr.ReadBytes(fix)
    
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
    let stat = sr.BaseStream.Seek(textStart, System.IO.SeekOrigin.Begin)
    let bytehead = sr.ReadBytes(headlen) 
    let stat = sr.Close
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
    let bs = System.IO.File.Open(fcsfile, System.IO.FileMode.Open)
    let sr = new System.IO.BinaryReader(bs)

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
            
