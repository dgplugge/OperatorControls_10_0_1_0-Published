Imports ServerDataStorageDatabase

Public Class DivaInfoFlagsList

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property

    Public Function NullDivaInfoList(letter As String) As List(Of String)

        NullDivaInfoList = (From row In DivaPathFlagList
                            Where row.DriveLetter = letter.ToUpper And row.DivaInfoFlag = True Select row.ServerPath).ToList

    End Function

    Public Function NullChecksumList(letter As String) As List(Of String)

        NullChecksumList = (From row In DivaPathFlagList
                            Where row.DriveLetter = letter.ToUpper And Not row.DivaInfoFlag And row.ChecksumFlag Select row.ServerPath).ToList

    End Function

    Public Function NullList(letter As String, diva As Boolean, checksum As Boolean) As List(Of String)

        NullList = (From row In DivaPathFlagList
                    Where row.DriveLetter = letter.ToUpper And row.DivaInfoFlag = diva And row.ChecksumFlag = checksum Select row.ServerPath).ToList

    End Function

    Public Function NullList(letter As String) As List(Of String)

        NullList = (From row In DivaPathFlagList
                    Where row.DriveLetter = letter.ToUpper Select row.ServerPath.Trim).ToList

    End Function


    Private mDivaPathFlagList = Nothing
    Public ReadOnly Property DivaPathFlagList() As List(Of DivaInfoFlags)
        Get
            If mDivaPathFlagList Is Nothing Then
                mDivaPathFlagList = (From row In LocalServerDivaInfoTableAdapter.GetDataByServer(Computer)
                                     Select New DivaInfoFlags(row.LocalServerPath, row.IsValidDivaFlagNull, row.IsCheckSumNull)).ToList
            End If
            Return mDivaPathFlagList
        End Get
    End Property


End Class
