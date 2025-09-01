Public Class FcsCompareRunsByChecksum

    Public Delegate Sub CompareEventHandler(ByVal idx As Integer, total As Integer)
    Public Shared Event CompareEvent As CompareEventHandler

    Public Delegate Sub CompareDoneHandler(flag As Boolean)
    Public Shared Event CompareDone As CompareDoneHandler

    Public Shared Function CompareRuns(run1 As String, run2 As String) As Boolean

        CompareRuns = False

        Dim CheckSumHash As New Hashtable

        Dim ProgressCount = 0
        CompareRuns = False

        If Not System.IO.Directory.Exists(run1) Then Exit Function
        If Not System.IO.Directory.Exists(run2) Then Exit Function

        Dim Run1Count = System.IO.Directory.GetFiles(run1).Length
        Dim Run2Count = System.IO.Directory.GetFiles(run2).Length
        Dim total = Run1Count + Run2Count

        If Run1Count = Run2Count Then
            Dim val
            Dim tmp As FCS_File
            Try
                Dim fil
                For Each fil In System.IO.Directory.GetFiles(run1)
                    tmp = New FCS_File(fil)
                    val = tmp.ChkSumStr()
                    If CheckSumHash.ContainsKey(val) Then Exit Function
                    CheckSumHash.Add(val, 1)
                    ProgressCount += 1
                    RaiseEvent CompareEvent(ProgressCount, total)
                Next
                For Each fil In System.IO.Directory.GetFiles(run2)
                    tmp = New FCS_File(fil)
                    val = tmp.ChkSumStr()
                    If Not CheckSumHash.ContainsKey(val) Then Exit Function
                    CheckSumHash(val) = CheckSumHash(val) + 1
                    ProgressCount += 1
                    RaiseEvent CompareEvent(ProgressCount, total)
                Next
                Dim item As DictionaryEntry
                CompareRuns = True
                For Each item In CheckSumHash
                    If Not item.Value = 2 Then CompareRuns = False
                Next
                RaiseEvent CompareDone(CompareRuns)
            Catch ex As Exception
                RaiseEvent CompareDone(False)
                CompareRuns = False
            End Try

        End If


    End Function
    ' dgp rev 6/13/2013 Compare two runs using checksums
    Public Shared Function CompareRuns(run1 As FCSRun, run2 As FCSRun) As Boolean

        CompareRuns = False

        Dim CheckSumHash As New Hashtable

        Dim ProgressCount = 0
        Dim total = run1.FCS_cnt + run2.FCS_cnt
        CompareRuns = False

        If run1.FCS_cnt = run2.FCS_cnt Then
            Dim idx
            Dim cnt = run1.FCS_cnt
            Dim val
            Dim tmp As FCS_File
            Try
                For idx = 0 To cnt - 1
                    tmp = run1.FCS_Files(idx)
                    val = tmp.ChkSumStr()
                    If CheckSumHash.ContainsKey(val) Then Exit Function
                    CheckSumHash.Add(val, 1)
                    ProgressCount += 1
                    RaiseEvent CompareEvent(ProgressCount, total)
                Next
                For idx = 0 To cnt - 1
                    tmp = run2.FCS_Files(idx)
                    val = tmp.ChkSumStr()
                    If Not CheckSumHash.ContainsKey(val) Then Exit Function
                    CheckSumHash(val) = CheckSumHash(val) + 1
                    ProgressCount += 1
                    RaiseEvent CompareEvent(ProgressCount, total)
                Next
                Dim item As DictionaryEntry
                CompareRuns = True
                For Each item In CheckSumHash
                    If Not item.Value = 2 Then CompareRuns = False
                Next
                RaiseEvent CompareDone(CompareRuns)
            Catch ex As Exception
                RaiseEvent CompareDone(False)
                CompareRuns = False
            End Try

        End If


    End Function

End Class
