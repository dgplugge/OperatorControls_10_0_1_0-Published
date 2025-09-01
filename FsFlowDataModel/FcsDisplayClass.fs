module FcsDisplayClass

type parameterDisplayClass (dataArray:int16[,]) = 

    let gateList = new System.Collections.Generic.Dictionary<int, seq<bool>>()
        
    let masterCount = dataArray.[0..0,*].Length
    let mutable masterList = 
        seq { for i in 1..masterCount do 
                yield true }
    
    let myUnfoldList =
        Seq.unfold (fun state ->
            if state > 10 then None
            else Some(state-1,state+2)
        ) 0 |> List.ofSeq

    let singleColumn = [|1;3;2;5;4;2;3;4;7|]
    let gatedIndices = [|true;false;true;false;true;false;true;false;true|]

    let valBoolPairList =
        singleColumn
        |> Array.map2 (fun l v -> v , l) gatedIndices

    let firstElementIf =        
        [| for idx in valBoolPairList do
               if snd idx then yield fst idx    
            |]                

    let zs =
        seq {
            for i in 0..9 do
                printfn "Adding %d" i
                if i%2 = 0 then yield i
        }

    member me.checkList =
        seq {
            let mutable cnt = 0
            for item in masterList do
                if item then yield item
        }
    member me.GatedCount = 
        masterList
        |> Seq.toArray
        |> Seq.length


    member me.cellCount = masterCount
    member me.masterIndices = 
        masterList
        |> Seq.toArray

    member me.parCount = dataArray.[*,0..0].Length

    member me.flatten (dataArray:'a[,]) = dataArray |> Seq.cast<'a>

    member me.arrayList =
        masterList
        |> Seq.toArray

    member me.myHistogram c =
        me.flatten dataArray.[c..c,*] 
        |> Seq.toArray
        |> Array.map (fun x -> x)
        |> Seq.countBy (fun x -> x)
        |> Seq.sort

    member me.selectColumn c =
        me.flatten dataArray.[c..c,*] 
        |> Seq.toArray
        |> Array.map (fun x -> x)

    member me.dataGateTup c =
        me.selectColumn c
        |> Array.map2 (fun l v -> v , l) me.arrayList

    member me.selectedCells c =        
        [| for idx in me.dataGateTup c  do
               if (snd idx) then yield fst idx    
            |]                

    member me.unselectedCells c =        
        [| for idx in me.dataGateTup c  do
               if not (snd idx) then yield fst idx    
            |]                

    member me.gatingColumnY c lo hi (dataArray:_[,]) =
        me.flatten dataArray.[c..c,*] 
        |> Seq.mapi (fun i x -> x > lo && x < hi)
        |> Seq.map2 (fun a b -> a && b) masterList

    member me.gatingColumnZ c lo hi (dataArray:_[,]) =
        let tmp =
            me.gatingColumnY c lo hi dataArray
        masterList <- tmp
        |> Seq.toArray        

    member me.gatingColumnX c lo hi (dataArray:_[,]) =
        me.flatten dataArray.[c..c,*] 
        |> Seq.mapi (fun i x -> x > lo && x < hi, i) 
        |> Seq.toArray
        |> Array.choose (fun (keep, idx) ->
            if keep then Some idx else None)  

    member me.gatedColumns c =
        me.flatten dataArray.[c..c,*] 
        |> Seq.map2 (fun a b -> a) masterList

    member me.countGates =
        gateList.Count

    member me.filteredIndices =
        me.masterIndices

    
