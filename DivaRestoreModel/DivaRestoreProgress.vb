Imports System.IO

Public Class DivaRestoreProgress

    Private mServerSourcePath As String
    Public ReadOnly Property ServerSourcePath() As String
        Get
            Return mServerSourcePath
        End Get
    End Property

    Public Class FileSizeInfo

        Private mFullSpec As String
        Public ReadOnly Property FullSpec() As String
            Get
                Return mFullSpec
            End Get
        End Property

        Private mFilename As String
        Public ReadOnly Property Filename() As String
            Get
                Return mFilename
            End Get
        End Property

        Private mFilesize As Double
        Public ReadOnly Property Filesize() As Double
            Get
                Return mFilesize
            End Get
        End Property

        Public Sub New(spec As String)

            mFullSpec = spec
            mFilename = System.IO.Path.GetFileName(spec)
            Dim myFile As New FileInfo(spec)
            '            mFilesize = (Math.Round((myFile.Length / 1024 ^ 2) * 100.0)) / 100.0
            mFilesize = (Math.Round((myFile.Length / 1024 ^ 2), 2))

        End Sub

    End Class

    Private mFileSizeInfoList = Nothing
    Public ReadOnly Property FileSizeInfoList() As List(Of FileSizeInfo)
        Get
            Return mFileSizeInfoList
        End Get
    End Property

    Private mTotalSize As Double = 0
    Public ReadOnly Property TotalSize() As Double
        Get
            Return mTotalSize
        End Get
    End Property
    Private Sub CalculateSize()

        mFileSizeInfoList = New List(Of FileSizeInfo)
        For Each item In System.IO.Directory.GetFiles(ServerSourcePath)
            mFileSizeInfoList.Add(New FileSizeInfo(item))
            mTotalSize += mFileSizeInfoList(mFileSizeInfoList.Count - 1).Filesize
        Next
        mTotalSize = Math.Round(mTotalSize, 2)

    End Sub

    Public Sub New(path As String)

        mServerSourcePath = path
        CalculateSize()

    End Sub



End Class
