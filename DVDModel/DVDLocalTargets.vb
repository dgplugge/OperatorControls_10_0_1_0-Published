Public Class DVDLocalTargets
    Public Property CurrentData As DVDLocalDataSet.DVDLocalDivaTableDataTable

    Private mDVDLocalDivaTableDataTable = Nothing
    Public ReadOnly Property DVDLocalDivaTableDataTable() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableDataTable Is Nothing Then mDVDLocalDivaTableDataTable = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableDataTable
        End Get
    End Property

    Private mDataSetMax As Integer = 4400
    Public Property DataSetMax() As Integer
        Get
            Return mDataSetMax
        End Get
        Set(ByVal value As Integer)
            mDataSetMax = value
        End Set
    End Property

    Private mDataSetNameList = Nothing
    Public ReadOnly Property DataSetNameList() As List(Of String)
        Get
            If mDataSetNameList Is Nothing Then RecalculateDataSets()
            Return mDataSetNameList
        End Get
    End Property

    Private mDataSetList = Nothing
    Public ReadOnly Property DataSetList() As List(Of Integer)
        Get
            If mDataSetList Is Nothing Then RecalculateDataSets()
            Return mDataSetList
        End Get
    End Property

    Private mDVDLocalRoot As String = "D:\DVDRoot"
    Public Property DVDLocalRoot() As String
        Get
            Return mDVDLocalRoot
        End Get
        Set(ByVal value As String)
            mDVDLocalRoot = value
        End Set
    End Property

    Private mTargetList = Nothing
    Public ReadOnly Property TargetList() As List(Of String)
        Get
            If mTargetList Is Nothing Then RecalculateTargets()
            Return mTargetList
        End Get
    End Property

    'Private mComputer As String = Environment.MachineName
    'Public ReadOnly Property Computer() As String
    '    Get
    '        Return mComputer
    '    End Get
    'End Property

    Public Sub RecalculateTargets()

        CurrentData = DVDLocalDivaTableDataTable.GetDataByDateOrder(DVDLocalController.Computer)
        mTargetList = New List(Of String)
        For idx = 0 To CurrentData.Count - 1
            '            If CurrentData(idx).DVDPath = "" Then
            Dim tmp = New DivaExperModel.DivaExperInfo(CurrentData(idx).LocalDivaPath.Trim)
            If tmp.UserAssignedFlag Then
                Try
                    Dim name = String.Format("{0}_{1}_{2}_{3}_{4}", tmp.SerialNumber, tmp.DateNameFormat, tmp.TimeNameFormat, tmp.NciUser, tmp.Rxxxxx)
                    If DataSetList(idx) < DataSetNameList.Count + 1 Then
                        Dim newpath = System.IO.Path.Combine(DVDLocalRoot, DataSetNameList(DataSetList(idx) - 1))
                        newpath = System.IO.Path.Combine(newpath, name)
                        newpath = System.IO.Path.Combine(newpath, tmp.ExperName)
                        DVDLocalDivaTableDataTable.UpdateTargetQuery(DVDLocalController.Computer, CurrentData(idx).LocalDivaPath.Trim, newpath)
                    End If
                Catch ex As Exception

                End Try
            End If
        Next

    End Sub

    Public Sub RecalculateDataSets()

        Dim firstrange = ""
        Dim lastrange = ""
        Dim datasetname = ""
        Dim dataset = 1
        Dim tally = 0
        mDataSetList = New List(Of Integer)
        mDataSetNameList = New List(Of String)

        CurrentData = DVDLocalDivaTableDataTable.GetDataByDateOrder(DVDLocalController.Computer)

        If CurrentData.Count = 0 Then Exit Sub

        firstrange = CurrentData(0).DivaYYYYMMDD
        For Each item In CurrentData
            lastrange = item.DivaYYYYMMDD
            If tally + item.ExperSize < DataSetMax Then
                tally += item.ExperSize
            Else
                tally = item.ExperSize
                dataset += 1
                datasetname = String.Format("{0}_{1}", firstrange, lastrange)
                If Not mDataSetNameList.Count = 0 Then
                    If datasetname = mDataSetNameList(mDataSetNameList.Count - 1) Then
                        datasetname = String.Format("{0}_", datasetname)
                    End If
                End If
                mDataSetNameList.Add(datasetname)
                firstrange = item.DivaYYYYMMDD
            End If
            mDataSetList.Add(dataset)
        Next
        mDataSetNameList.Add("Active")

    End Sub

End Class
