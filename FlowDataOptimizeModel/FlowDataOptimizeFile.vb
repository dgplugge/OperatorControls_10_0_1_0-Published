Imports FsFcsFileOpt
Public Class FlowDataOptimizeFile

    Private mFileSpec As String
    Public ReadOnly Property FileSpec() As String
        Get
            Return mFileSpec
        End Get
    End Property

    Private mFcsFile As FcsFileInfo.FCS_File
    Public ReadOnly Property FcsFile() As FcsFileInfo.FCS_File
        Get
            Return mFcsFile
        End Get
    End Property

    Public Sub New(spec As String)

        mFileSpec = spec
        mFcsFile = New FcsFileInfo.FCS_File(FileSpec)
        mFsFcsFile = New FsFcsFileOpt.fcsDataClass1(FileSpec)
        mFcsFileInfo = New FcsFileInfo.FcsFileInfo(FileSpec)
        RequiredHeaderInfo()

    End Sub

    Private mByteStringArray = Nothing
    Public ReadOnly Property ByteStringArray() As List(Of String)
        Get
            If mByteStringArray Is Nothing Then DataInfo()
            Return mByteStringArray
        End Get
    End Property

    Private mSingleArray = Nothing
    Public ReadOnly Property SingleArray() As List(Of Single)
        Get
            If mSingleArray Is Nothing Then DataInfo()
            Return mSingleArray
        End Get
    End Property


    Private mDataArray = Nothing
    Public ReadOnly Property DataArray() As List(Of List(Of Single))
        Get
            If mDataArray Is Nothing Then DataInfo()
            Return mDataArray
        End Get
    End Property

    Private mFcsFileInfo As FcsFileInfo.FcsFileInfo
    Public Property FcsFileInfo() As FcsFileInfo.FcsFileInfo
        Get
            Return mFcsFileInfo
        End Get
        Set(ByVal value As FcsFileInfo.FcsFileInfo)
            mFcsFileInfo = value
        End Set
    End Property

    Private mPrefix As String
    Public Property Prefix() As String
        Get
            Return mPrefix
        End Get
        Set(ByVal value As String)
            mPrefix = value
        End Set
    End Property

    Private mVersion As String
    Public Property Version() As String
        Get
            Return mVersion
        End Get
        Set(ByVal value As String)
            mVersion = value
        End Set
    End Property

    Private mPointerList As List(Of Integer)
    Public Property PointerList() As List(Of Integer)
        Get
            Return mPointerList
        End Get
        Set(ByVal value As List(Of Integer))
            mPointerList = value
        End Set
    End Property

    Private mBeginData As Integer
    Public Property BeginData() As Integer
        Get
            Return mBeginData
        End Get
        Set(ByVal value As Integer)
            mBeginData = value
        End Set
    End Property

    Private mEndData As Integer
    Public Property EndData() As Integer
        Get
            Return mEndData
        End Get
        Set(ByVal value As Integer)
            mEndData = value
        End Set
    End Property

    Private mHeader As Hashtable
    Public Property Header() As Hashtable
        Get
            Return mHeader
        End Get
        Set(ByVal value As Hashtable)
            mHeader = value
        End Set
    End Property

    Private mStatusMessage As String
    Public Property StatusMessage() As String
        Get
            Return mStatusMessage
        End Get
        Set(ByVal value As String)
            mStatusMessage = value
        End Set
    End Property

    Private Sub RequiredHeaderInfo()

        If FcsFile.Valid Then
            Prefix = FcsFileInfo.FcsFilePrefix.PrefixString
            Version = FcsFileInfo.FcsFilePrefix.Version
            PointerList = FcsFileInfo.FcsFilePrefix.PointerList
            BeginData = PointerList(2)
            EndData = PointerList(3)
            If Not FcsFileInfo.FcsFilePrefix.Version = "2.0" Then
                BeginData = CLng(FcsFileInfo.FcsFileHeader.Header("$BEGINDATA"))
                EndData = CLng(FcsFileInfo.FcsFileHeader.Header("$ENDDATA"))
            End If
            Header = FcsFileInfo.FcsFileHeader.Header
        Else
            StatusMessage = FcsFileInfo.FcsFilePrefix.StatusMessage
        End If

    End Sub

    Public Sub DataInfo()

        Dim ParCnt = CInt(FcsFile.Header("$PAR"))
        Dim ByteOrd = FcsFile.Header("$BYTEORD")
        Dim DataType = FcsFile.Header("$DATATYPE")
        Dim ByteCnt = CInt(FcsFile.Header("$P1B") / 8)
        Dim Reso = CInt(FcsFile.Header("$P1R"))
        Dim Total = CInt(FcsFile.Header("$TOT"))

        mByteStringArray = New List(Of String)

        FcsFile.Read_Data(BeginData, EndData)
        Dim mybyteArray = FcsFile.Datablock
        mDataArray = New List(Of List(Of Single))
        mSingleArray = New List(Of Single)

        If DataType = "F" And ByteCnt = 4 Then

            For startIndex = 0 To ((ParCnt - 1) * ByteCnt) Step ByteCnt
                Try
                    mByteStringArray.Add(String.Format("{0} {1} {2} {3}",
                                String.Format("{0:X2}", mybyteArray(startIndex)),
                                String.Format("{0:X2}", mybyteArray(startIndex + 1)),
                                String.Format("{0:X2}", mybyteArray(startIndex + 2)),
                                String.Format("{0:X2}", mybyteArray(startIndex + 3))))
                Catch ex As Exception

                End Try
            Next

            '            mFsFcsFile = New FsFcsFileOpt.fcsDataClass1(FileSpec)
            For EventIndex = 0 To 2 - 1
                Dim tmp = New List(Of Single)
                For ParIndex = 0 To ParCnt
                    Try
                        mSingleArray.Add(mFsFcsFile.MatrixArray(ParIndex, EventIndex))
                        '                        tmp.Add(mFsFcsFile.MatrixArray(ParIndex, EventIndex))
                        '                        tmp.Add(System.BitConverter.ToSingle(mybyteArray.ToArray, startIndex))
                    Catch ex As Exception

                    End Try
                Next
            Next

            Dim info = mFsFcsFile.MatrixArray
            Dim info2 = mFsFcsFile.Parameter(5)
            Dim info3 = mFsFcsFile.Parameter(6)

        ElseIf DataType = "I" And ByteCnt = 2 Then
            Dim tmp = New List(Of Single)

            For startIndex = 0 To ((ParCnt - 1) * ByteCnt) Step ByteCnt
                Try
                    mByteStringArray.Add(String.Format("{0} {1}",
                                String.Format("{0:X2}", mybyteArray(startIndex)),
                                String.Format("{0:X2}", mybyteArray(startIndex + 1))))
                    tmp.Add(CSng(System.BitConverter.ToInt16(mybyteArray.Reverse.ToArray, startIndex)))
                Catch ex As Exception

                End Try
            Next
            mDataArray.Add(tmp)
        End If

    End Sub

    Public mCurrentData

    Private mFsFcsFile As FsFcsFileOpt.fcsDataClass1
    Property FsFcsFile As FsFcsFileOpt.fcsDataClass1
        Get
            Return mFsFcsFile
        End Get
        Set(value As FsFcsFileOpt.fcsDataClass1)
            mFsFcsFile = value
        End Set
    End Property

    Public Function GetParameter(par As Integer) As Double()

        Dim parx = FsFcsFile.getPar(mCurrentData, par - 1)

        Dim info = FsFcsFile.dataArray

        Dim dataCnt = FsFcsFile.CellCount

        Dim newarr(dataCnt) As Double
        Dim cnt = 0
        For Each item In parx
            Try
                newarr(cnt) = CDbl(item)
                cnt += 1
            Catch ex As Exception

            End Try
        Next

        GetParameter = newarr

    End Function


End Class
