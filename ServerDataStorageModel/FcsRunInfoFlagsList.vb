Imports ServerDataStorageDatabase

Public Class FcsRunInfoFlagsList

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mLocalServerFcsRunInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerFcsRunInfoTableAdapter() As ServerDataStorageDataSetTableAdapters.LocalServerFcsRunInfoTableAdapter
        Get
            If mLocalServerFcsRunInfoTableAdapter Is Nothing Then mLocalServerFcsRunInfoTableAdapter = New ServerDataStorageDataSetTableAdapters.LocalServerFcsRunInfoTableAdapter
            Return mLocalServerFcsRunInfoTableAdapter
        End Get
    End Property

    Public Function DriveFcsRunInfoList(letter As String) As List(Of String)

        DriveFcsRunInfoList = (From row In FcsRunPathFlagList
                               Where row.DriveLetter = letter.ToUpper = True Select row.ServerPath.Trim).ToList

    End Function

    Public Function NullFcsRunInfoList(letter As String) As List(Of String)

        NullFcsRunInfoList = (From row In FcsRunPathFlagList
                              Where row.DriveLetter = letter.ToUpper And row.FcsRunInfoFlag = True Select row.ServerPath.Trim).ToList

    End Function

    Public Function NullChecksumList(letter As String) As List(Of String)

        NullChecksumList = (From row In FcsRunPathFlagList
                            Where row.DriveLetter = letter.ToUpper And row.ChecksumFlag Select row.ServerPath.Trim).ToList

    End Function

    Public Function NullUserList(letter As String) As List(Of String)

        NullUserList = (From row In FcsRunPathFlagList
                        Where row.DriveLetter = letter.ToUpper And row.FcsUserFlag Select row.ServerPath.Trim).ToList

    End Function


    Private mNewlyScannedFcsRunPathList As List(Of String) = New List(Of String)
    Public Property NewlyScannedFcsRunPathList() As List(Of String)
        Get
            Return mNewlyScannedFcsRunPathList
        End Get
        Set(ByVal value As List(Of String))
            mNewlyScannedFcsRunPathList = value
        End Set
    End Property


    Private mAllMissingList = Nothing
    Public ReadOnly Property AllMissingList() As List(Of String)
        Get
            If mAllMissingList Is Nothing Then
                mAllMissingList = NewlyScannedFcsRunPathList.Where(Function(p) Not FcsRunPathFlagList.Any(Function(p2) p2.ServerPath.Trim = p.Trim)).ToList
            End If
            Return mAllMissingList
        End Get
    End Property

    Public Function MissingList(letter As String) As List(Of String)

        MissingList = (From row In AllMissingList
                       Where row.Substring(0, 1).ToUpper = letter.ToUpper Select row.Trim).ToList

    End Function


    Public Function NullList(letter As String, diva As Boolean, checksum As Boolean) As List(Of String)

        NullList = (From row In FcsRunPathFlagList
                    Where row.DriveLetter = letter.ToUpper And row.FcsRunInfoFlag = diva And row.ChecksumFlag = checksum Select row.ServerPath).ToList

    End Function

    Public Function NullList(letter As String) As List(Of String)

        NullList = (From row In FcsRunPathFlagList
                    Where row.DriveLetter = letter.ToUpper Select row.ServerPath.Trim).ToList

    End Function


    Private mFcsRunPathFlagList = Nothing

    Public Sub New()

    End Sub

    Public ReadOnly Property FcsRunPathFlagList() As List(Of FcsRunInfoFlags)
        Get
            If mFcsRunPathFlagList Is Nothing Then
                mFcsRunPathFlagList = (From row In LocalServerFcsRunInfoTableAdapter.GetDataByServer(Computer)
                                       Select New FcsRunInfoFlags(row.LocalServerPath, row.IsValidFcsRunFlagNull, row.IsCheckSumFullNull, row.IsAssignedUserFlagNull)).ToList
            End If
            Return mFcsRunPathFlagList
        End Get
    End Property


End Class
