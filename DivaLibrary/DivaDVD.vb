Imports HelperClasses

Public Class DivaDVD

    ' dgp rev 4/27/2010 recursive tree delete, replacement for system.io.directory.delete
    ' routine creates scan list, archived list and filtered list
    Private Shared mDVDRoot = Nothing

    ' dgp rev 9/6/2011 DVD Root
    Public Shared ReadOnly Property DVDRoot As String
        Get
            If mDVDRoot Is Nothing Then
                mDVDRoot = System.IO.Path.Combine(Utility.LargestDrive, "DVD")
                For Each item In Utility.LocalDrives
                    If System.IO.Directory.Exists(System.IO.Path.Combine(item, "DVD")) Then
                        mDVDRoot = System.IO.Path.Combine(item, "DVD")
                    End If
                Next
            End If
            Return mDVDRoot
        End Get
    End Property

    ' dgp rev 1/17/2012
    Public Shared ReadOnly Property DVDMax
        Get
            Return 4.2 * (1024.0 ^ 3.0)
        End Get
    End Property

    Private Shared mDVDCollection As Collection

    Private Class DateSetClass

        Private Shared mDateSetSize = 0.0

        Public Shared ReadOnly Property DataSetSize As Double
            Get
                Return mDateSetSize
            End Get
        End Property

    End Class

    Private Shared mRootPath = Nothing
    Public Shared ReadOnly Property DVDRootPath As String
        Get
            If mRootPath Is Nothing Then
                For Each drv In Utility.LocalDrives
                    If System.IO.Directory.Exists(System.IO.Path.Combine(drv, "DVD")) Then
                        mRootPath = System.IO.Path.Combine(drv, "DVD")
                    End If
                Next
            End If
            Return mRootPath
        End Get
    End Property

    Private Shared mobjUnique As DivaScan.UniqueClass
    Private Shared mDateSize As Hashtable
    Private Shared mDateList As ArrayList
    Private Shared mDivaScanObj As DivaScan.DivaScanSet

    Private Shared mCurPath As String = ""
    Public Shared ReadOnly Property DateSize(ByVal path) As Hashtable
        Get
            If Not mCurPath = path Then
                mDateSize = New Hashtable
                mCurPath = path
                mDivaScanObj = New DivaScan.DivaScanSet(path)
                mDateList = mDivaScanObj.DateList
                For Each item In mDateList
                    mDateSize.Add(item, mDivaScanObj.DateSize(item))
                Next
            End If
            Return mDateSize
        End Get
    End Property

    ' dgp rev 11/9/2011
    Public Shared Sub ReorderDVD(ByVal path)


    End Sub

    Private Shared mDVDContainer As ArrayList

    ' dgp rev 11/9/2011 Break into DVDMax limited containers
    Private Shared Sub AnalyzeDVD()

        mDVDContainer = New ArrayList
        Dim tmp = New ArrayList
        Dim item
        'Dim dvdmax = 1.0
        Dim tally = 0.0
        For Each item In mobjUnique.DVDDateArray
            tally += mobjUnique.DVDPath2Size(mobjUnique.DVDDate2Path(item)) / (1024.0 ^ 3)
            If tally > DivaExperTracker.DVDMax Then
                tally = mobjUnique.DVDPath2Size(mobjUnique.DVDDate2Path(item)) / (1024.0 ^ 3)
                mDVDContainer.Add(tmp)
                tmp = New ArrayList
            End If
            tmp.Add(mobjUnique.DVDDate2Path(item))
        Next
        If tmp.Count > 0 Then mDVDContainer.Add(tmp)

    End Sub

    Private Shared mFolderNames As New ArrayList

    Private Shared mDateRange As New ArrayList
    Private Shared mNewPath As New Hashtable
    Private Shared mDuplicates As New ArrayList
    Public Shared ReadOnly Property Duplicates As ArrayList
        Get
            Return mDuplicates
        End Get
    End Property

    ' dgp rev 11/9/2011
    Private Shared Sub NewFolders()

        Dim root = "Root"
        Dim pathlist As ArrayList
        Dim first
        Dim second
        Dim range
        Dim experpath
        Dim index = 0
        mNewExperPath = New Hashtable
        mDuplicates = New ArrayList
        For Each pathlist In mDVDContainer
            index += 1
            first = Format(Convert.ToDateTime(mobjUnique.DVDPath2Date(pathlist(0))), "yyyyMMdd")
            second = Format(Convert.ToDateTime(mobjUnique.DVDPath2Date(pathlist(pathlist.Count - 1))), "yyyyMMdd")
            range = String.Format("{0}_{1}_{2}", DivaExperTracker.CytName, first, second)
            If index = mDVDContainer.Count Then range = "Active"
            For Each experpath In pathlist
                Dim dat = Format(Convert.ToDateTime(mobjUnique.DVDPath2Date(experpath)), "yyyyMMdd")
                Dim unique = mobjUnique.DVDPath2Unique(experpath)
                If mNewExperPath.ContainsKey(experpath) Then
                    mDuplicates.Add(experpath)
                Else
                    mNewExperPath.Add(experpath, String.Format("{0}\{1}\{2}\{3}", DivaDVD.DVDRoot, range, dat, unique))
                End If
            Next
        Next

    End Sub

    ' dgp rev 11/9/2011
    Private Shared Sub RenameExperiments()

        Dim path As DictionaryEntry
        For Each path In mNewExperPath
            Dim parent = System.IO.Path.GetDirectoryName(path.Value)
            If Not path.Key = path.Value Then
                If HelperClasses.Utility.Create_Tree(parent) Then
                    System.IO.Directory.Move(path.Key, path.Value)
                End If
            End If
        Next

    End Sub

    ' dgp rev 11/9/2011
    Private Shared Sub RemoveEmptyDirectory(ByVal path As String)

        If System.IO.Directory.Exists(path) Then
            If System.IO.Directory.GetFiles(path).Count = 0 Then
                If System.IO.Directory.GetDirectories(path).Count = 0 Then
                    Try
                        System.IO.Directory.Delete(path)
                        Dim parent = System.IO.Path.GetDirectoryName(path)
                        If System.IO.Directory.GetDirectories(parent).Count = 0 Then RemoveEmptyDirectory(parent)
                    Catch ex As Exception

                    End Try
                Else
                    Dim subpath
                    For Each subpath In System.IO.Directory.GetDirectories(path)
                        RemoveEmptyDirectory(subpath)
                    Next
                End If
            End If
        Else
            Dim info = ""
        End If

    End Sub

    ' dgp rev 11/9/2011
    Private Shared Sub RemoveEmptyDirectories()

        RemoveEmptyDirectory(DivaDVD.DVDRoot)

    End Sub

    Private Shared mNewExperPath As New Hashtable

    ' dgp rev 11/17/2011
    Private Shared Sub RemoveDuplicates()

        If mobjUnique.DuplicateExperList.Count = 0 Then Exit Sub
        Dim item As ArrayList
        For Each item In mobjUnique.DuplicateExperList
            If DivaLibrary.FCSCompareRuns.Compare(item(0), item(1)) Then
                Dim file
                For Each file In System.IO.Directory.GetFiles(item(0))
                    System.IO.File.Delete(file)
                Next
                If System.IO.Directory.GetFiles(item(0)).Count = 0 Then
                    System.IO.Directory.Delete(item(0))
                End If
            End If
        Next

    End Sub


    ' dgp rev 11/9/2011
    Private Shared Sub ReorderDVD()


        AnalyzeDVD()

        NewFolders()

        RemoveDuplicates()

        RenameExperiments()

        RemoveEmptyDirectories()

    End Sub

End Class
