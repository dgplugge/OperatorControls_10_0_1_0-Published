Imports HelperClasses

Public Class DVDLocalConfig

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private Shared mCytometerConfigTableTableAdapter = Nothing
    Public Shared ReadOnly Property CytometerConfigTableTableAdapter() As DVDLocalDataSetTableAdapters.CytometerConfigTableTableAdapter
        Get
            If mCytometerConfigTableTableAdapter Is Nothing Then mCytometerConfigTableTableAdapter = New DVDLocalDataSetTableAdapters.CytometerConfigTableTableAdapter
            Return mCytometerConfigTableTableAdapter
        End Get
    End Property

    Private Shared Function GetDVDRoot() As String

        GetDVDRoot = ""
        Dim rows = CytometerConfigTableTableAdapter.GetDataByKeyword(Computer, "DVDRoot")
        Dim results = (From row In rows Select row.Value).ToList
        If Not results.Count = 0 Then
            GetDVDRoot = results.Item(0).Trim
        Else
            If DVDRootFound Then
                GetDVDRoot = DVDRoot
                SaveDVDRoot(GetDVDRoot)
            End If
        End If

    End Function

    Private Shared mDVDRoot = Nothing
    Public Shared ReadOnly Property DVDRoot() As String
        Get
            If mDVDRoot Is Nothing Then ScanDVDRoot()
            Return mDVDRoot
        End Get
    End Property

    Private Shared mDVDRootFound = Nothing
    Public Shared ReadOnly Property DVDRootFound() As Boolean
        Get
            If mDVDRootFound Is Nothing Then ScanDVDRoot()
            Return mDVDRootFound
        End Get
    End Property

    Private Shared mDivaRoot = Nothing
    Public Shared ReadOnly Property DivaRoot() As String
        Get
            If mDivaRoot Is Nothing Then ScanDivaRoot()
            Return mDivaRoot
        End Get
    End Property

    Private Shared mDivaRootFound = Nothing
    Public Shared ReadOnly Property DivaRootFound() As Boolean
        Get
            If mDivaRootFound Is Nothing Then ScanDivaRoot()
            Return mDivaRootFound
        End Get
    End Property

    Private Shared Sub ScanDivaRoot()

        mDivaRoot = ""
        mDivaRootFound = False
        For Each drv In HelperClasses.Utility.LocalDrives
            Dim tst = String.Format("{0}BDExport", drv)
            If System.IO.Directory.Exists(tst) Then
                mDivaRoot = tst
                mDivaRootFound = True
            End If
        Next

    End Sub

    Private Shared mXMLInfo As Dynamic = Nothing
    Public Shared ReadOnly Property XMLInfo As Dynamic
        Get
            If mXMLInfo Is Nothing Then mXMLInfo = New Dynamic("DivaScan")
            Return mXMLInfo
        End Get
    End Property


    Private Shared Sub ScanDVDRoot()

        mDVDRoot = ""
        mDVDRootFound = False
        For Each drv In HelperClasses.Utility.LocalDrives
            Dim tst = String.Format("{0}DVD", drv)
            If System.IO.Directory.Exists(tst) Then
                mDVDRoot = tst
                mDVDRootFound = True
            End If
        Next

    End Sub

    Private Shared Function GetDivaRoot() As String

        GetDivaRoot = ""
        Dim rows = CytometerConfigTableTableAdapter.GetDataByKeyword(Computer, "DivaRoot")
        Dim results = (From row In rows Select row.Value).ToList

        If Not results.Count = 0 Then
            GetDivaRoot = results.Item(0).Trim
        Else
            If DivaRootFound Then
                GetDivaRoot = DivaRoot
                SaveDivaRoot(GetDivaRoot)
            Else
                If XMLInfo.Exists("DivaRoot") Then
                    GetDivaRoot = XMLInfo.GetSetting("DivaRoot")
                    SaveDivaRoot(GetDivaRoot)
                End If

            End If
        End If


    End Function



    Private Shared Sub SaveDivaRoot(val As String)

        If CytometerConfigTableTableAdapter.ScalarQueryKeywordCount(Computer, "DivaRoot") Is Nothing Then
            CytometerConfigTableTableAdapter.InsertQueryKeywordValue(Computer, "DivaRoot", val)
        Else
            CytometerConfigTableTableAdapter.UpdateQueryKeywordValue(Computer, "DivaRoot", val)
        End If

    End Sub


    Private Shared mLocalDivaRoot = Nothing
    Public Shared Property LocalDivaRoot() As String
        Get
            If mLocalDivaRoot Is Nothing Then
                mLocalDivaRoot = GetDivaRoot()
            End If
            Return mLocalDivaRoot
        End Get
        Set(ByVal value As String)
            mLocalDivaRoot = value
            SaveDivaRoot(value)
        End Set
    End Property

    '    update LocalConfigTable  Set Value=@Value where (Computer = @Computer And Keyword = @Keyword)
    'If @@ROWCOUNT=0
    '   insert into LocalConfigTable  (Keyword) values(@Value)
    '    update LocalConfigTable  Set Value=@Value where ([Computer] = @Computer And [Keyword] = @Keyword)
    'If @@ROWCOUNT=0
    '   insert into LocalConfigTable  ([Computer], [Keyword], [Value]) values(@Computer, @Keyword, @Value)



    Private Shared Sub SaveDVDRoot(val As String)

        If CytometerConfigTableTableAdapter.ScalarQueryKeywordCount(Computer, "DVDRoot") Is Nothing Then
            CytometerConfigTableTableAdapter.InsertQueryKeywordValue(Computer, "DVDRoot", val)
        Else
            CytometerConfigTableTableAdapter.UpdateQueryKeywordValue(Computer, "DVDRoot", val)
        End If

    End Sub

    Private Shared mLocalDVDRoot = Nothing
    Public Shared Property LocalDVDRoot() As String
        Get
            If mLocalDVDRoot Is Nothing Then
                mLocalDVDRoot = GetDVDRoot()
            End If
            Return mLocalDVDRoot
        End Get
        Set(ByVal value As String)
            mLocalDVDRoot = value
            SaveDVDRoot(value)
        End Set
    End Property


End Class
