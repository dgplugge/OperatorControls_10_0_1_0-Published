Imports DVDModel

Public Class FcsUploadConfig

    Private Shared mSettingsInfo = Nothing
    Public Shared ReadOnly Property SettingsInfo() As HelperClasses.Dynamic
        Get
            If mSettingsInfo Is Nothing Then mSettingsInfo = New HelperClasses.Dynamic("LocalFcsInfo")
            Return mSettingsInfo
        End Get
    End Property

    Private Shared mFcsRoot = Nothing
    Public Shared ReadOnly Property FcsRoot() As String
        Get
            If mFcsRoot Is Nothing Then EstablishConfig()
            Return mFcsRoot
        End Get
    End Property

    Private Shared Sub EstablishConfig()

        If CytometerConfigTableTableAdapter.ScalarQueryKeywordCount(Computer, "FcsRoot") IsNot Nothing Then
            '            Dim rows = CytometerConfigTableTableAdapter.GetDataByKeyword(Computer, "FcsRoot")
            mFcsRoot = (From row In CytometerConfigTableTableAdapter.GetDataByKeyword(Computer, "FcsRoot") Select row.Value).FirstOrDefault.ToString.Trim
        Else
            If SettingsInfo.Exists("FcsRoot") Then
                mFcsRoot = SettingsInfo.GetSetting("FcsRoot")
            Else
                mFcsRoot = "C:\"
            End If
            CytometerConfigTableTableAdapter.InsertQueryKeywordValue(Computer, "FcsRoot", mFcsRoot)
        End If

    End Sub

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

    Public Shared Sub UpdateFcsRoot(val As String)

        If CytometerConfigTableTableAdapter.ScalarQueryKeywordCount(Computer, "FcsRoot") Is Nothing Then
            CytometerConfigTableTableAdapter.InsertQueryKeywordValue(Computer, "FcsRoot", val)
        Else
            CytometerConfigTableTableAdapter.UpdateQueryKeywordValue(Computer, "FcsRoot", val)
        End If

    End Sub

End Class
