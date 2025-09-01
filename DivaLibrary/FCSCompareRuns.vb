Public Class FCSCompareRuns

    Public Shared Function Compare(ByVal objPath1 As String, ByVal objPath2 As String) As Boolean

        Compare = True
        Dim objRun1 As FCS_Classes.FCSRun
        Dim objRun2 As FCS_Classes.FCSRun
        If System.IO.Directory.Exists(objPath1) And System.IO.Directory.Exists(objPath2) Then
            objRun1 = New FCS_Classes.FCSRun(objPath1)
            If objRun1.Valid_Run Then
                objRun2 = New FCS_Classes.FCSRun(objPath2)
                If objRun2.Valid_Run Then
                    Return Compare(objRun1, objRun2)
                End If
            End If
        End If

    End Function

    Public Shared Function Compare(ByVal objRun1 As FCS_Classes.FCSRun, ByVal objRun2 As FCS_Classes.FCSRun) As Boolean

        Compare = True
        Dim List1 As Hashtable = objRun1.ChkSum_List
        Dim chk As DictionaryEntry
        Dim missing = objRun1.ChkSum_List.Keys
        For Each chk In objRun2.ChkSum_List
            If List1.ContainsKey(chk.Key) Then
                If List1(chk.Key) = chk.Value Then
                    List1.Remove(chk.Key)
                End If
            End If
        Next
        Return List1.Count = 0

    End Function

End Class
