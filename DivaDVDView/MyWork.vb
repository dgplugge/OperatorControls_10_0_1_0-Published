Imports HelperClasses

' Name:     MyWork  
' Author:   Donald G Plugge
' Date:     12/22/2010
' Purpose:  Module to facilitate work tracking

Public Class MyWork

    Private Shared mXMLSpec = Application.LocalUserAppDataPath
    Private Shared mCurName = "Results"
    Private Shared mResults As ArrayList

    Public Shared ReadOnly Property Results
        Get
            Return mResults
        End Get
    End Property

    ' dgp rev 11/19/2010
    Private Shared mScanList As Hashtable = Nothing

    Public Shared ReadOnly Property ScanList
        Get
            If mScanList Is Nothing Then ScanDrives()
            Return mScanList
        End Get
    End Property

    ' dgp rev 11/12/2010
    Delegate Sub ScanEventHandler()
    Public Shared Event ScanEvent As ScanEventHandler

    ' dgp rev 11/10/2010
    Public Shared Sub ScanThread()

        Dim drv
        Dim subfld
        mResults = New ArrayList
        For Each drv In MyWork.DiskArray
            If MyWork.ScanList(drv) Then
                For Each subfld In System.IO.Directory.GetDirectories(drv)
                    RecursiveScan(subfld, 1, False)
                Next
            End If
        Next
        RaiseEvent ScanEvent()

    End Sub

    Private Shared mDiskArray As ArrayList = Nothing

    Public Shared ReadOnly Property DiskArray As ArrayList
        Get
            If mDiskArray Is Nothing Then ScanDrives()
            Return mDiskArray
        End Get
    End Property

    ' dgp rev 12/22/2010 Scan drives
    Public Shared Sub ScanDrives()

        mDiskArray = Utility.LocalDrives
        mScanList = New Hashtable
        Dim drv
        For Each drv In mDiskArray
            mScanList.Add(drv, True)
        Next
    End Sub

    Public Shared Sub SaveList()

        Dim node As XElement
        Dim xml = New XElement("Matches")
        Dim item As DictionaryEntry
        For Each item In mScanList
            node = New XElement("Match",
               New XAttribute("Full", item.Key),
               New XElement("Created", System.IO.File.GetCreationTime(item.Key)))
            xml.Add(node)
        Next

        xml.Save(System.IO.Path.Combine(mXMLSpec, mCurName + ".xml"))

    End Sub

    Private Shared mFileMatch As String = "*.vb"
    Public Shared Property FileMatch As String
        Get
            Return mFileMatch
        End Get
        Set(ByVal value As String)
            mFileMatch = value
        End Set
    End Property

    ' dgp rev 11/12/2010 
    Private Shared Sub RecursiveScan(ByVal path As String, ByVal level As Integer, ByVal onoff As Boolean)

        If Not System.IO.Directory.Exists(path) Then Exit Sub

        Dim fld

        Dim flag = False
        For Each fld In System.IO.Directory.GetDirectories(path)
            If (System.IO.Path.GetFileNameWithoutExtension(fld) = "My Project") Then
                flag = True
                Exit For
            End If
        Next

        If flag Then
            If System.IO.Directory.GetFiles(path, mFileMatch).Count > 0 Then
                Dim item
                For Each item In System.IO.Directory.GetFiles(path, mFileMatch)
                    mResults.Add(item)
                Next
            End If
        End If

        If flag Then Exit Sub

        Try
            If System.IO.Directory.GetDirectories(path).Count > 0 Then
                For Each subfld In System.IO.Directory.GetDirectories(path)
                    RecursiveScan(subfld, level + 1, onoff)
                Next
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Shared mDate As DateTime = Now()
    Public Shared Property StartingDate As DateTime
        Get
            Return mDate
        End Get
        Set(ByVal value As DateTime)
            mDate = value
        End Set
    End Property

    Public Shared Sub KillThread()

        If mThread IsNot Nothing Then
            If mThread.ThreadState = Threading.ThreadState.Running Then
                mThread.Abort()
            End If
        End If

    End Sub

    Private Shared mThread As Threading.Thread
    ' dgp rev 11/19/2010
    Public Shared Sub ScanSinceStart()

        mThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanSinceThread))
        mThread.Name = "Scan Source"
        mThread.Start()

    End Sub

    ' dgp rev 12/22/2010 Clear the results list
    Public Shared Sub ClearResults()

        mResults = New ArrayList

    End Sub

    ' dgp rev 11/12/2010
    Public Shared Sub ScanStart()

        mThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanThread))
        mThread.Name = "Scan Source"
        mThread.Start()

    End Sub

    ' dgp rev 11/19/2010
    Private Shared Sub ScanSinceThread()

        Dim drv
        Dim subfld
        mResults = New ArrayList
        For Each drv In MyWork.DiskArray
            If MyWork.ScanList(drv) Then
                Dim start = System.IO.Path.Combine(drv, "MyCode")
                If System.IO.Directory.Exists(start) Then
                    For Each subfld In System.IO.Directory.GetDirectories(start)
                        MyWork.RecursiveScanSince(subfld, 1)
                    Next
                End If
            End If
        Next
        RaiseEvent ScanEvent()

    End Sub


    ' dgp rev 11/12/2010 
    Public Shared Sub RecursiveScanSince(ByVal path As String, ByVal level As Integer)

        If level > 7 Then Exit Sub

        If Not System.IO.Directory.Exists(path) Then Exit Sub

        Dim fld

        Dim flag = False
        For Each fld In System.IO.Directory.GetDirectories(path)
            If (System.IO.Path.GetFileNameWithoutExtension(fld) = "My Project") Then
                flag = True
                Exit For
            End If
        Next

        If flag Then
            If System.IO.Directory.GetFiles(path, mFileMatch).Count > 0 Then
                Dim item
                For Each item In System.IO.Directory.GetFiles(path, mFileMatch)
                    If System.IO.File.GetLastWriteTime(item) > mDate Then
                        If Not System.IO.Path.GetExtension(System.IO.Path.GetFileNameWithoutExtension(item)).ToLower.Contains(".designer") Then
                            mResults.Add(item)
                        End If
                    End If
                Next
            End If
        End If

        If flag Then Exit Sub

        Try
            If System.IO.Directory.GetDirectories(path).Count > 0 Then
                For Each subfld In System.IO.Directory.GetDirectories(path)
                    RecursiveScanSince(subfld, level + 1)
                Next
            End If
        Catch ex As Exception

        End Try


    End Sub



End Class
