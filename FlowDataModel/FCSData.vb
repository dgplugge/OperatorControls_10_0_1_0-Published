Imports System.IO
Imports System.Security.Cryptography


Public Class FCSData

    Public Delegate Sub FullDataReadCompleteEventHandler(count As Int64)
    Public Event FullDataReadCompleteEvent As FullDataReadCompleteEventHandler


    Private mDataBlock
    Private mFullRead As Boolean = False

    Private md5_obj As MD5CryptoServiceProvider
    Private mChkSum() As Byte

    Public ReadOnly Property Datablock() As Byte()
        Get
            If (mDataBlock Is Nothing) Then ReadAllData()
            Return mDataBlock
        End Get
    End Property

    Private mErrorMessage As String
    Private mValidData As Boolean
    Private mDataByteCount As Int32

    Private mTimeHash As New Hashtable
    Public ReadOnly Property TimeHash As Hashtable
        Get
            Return mTimeHash
        End Get
    End Property


    Private Sub ReadAllData()

        mDataByteCount = DataInfo.Pointers(4) - DataInfo.Pointers(3) + 1

        ' dgp rev 3/5/08 change reader to readonly access to allow protected files
        Try
            Dim bin_Reader As New BinaryReader(File.Open(DataInfo.FullSpec, FileMode.Open, FileAccess.Read))
            bin_Reader.BaseStream.Seek(DataInfo.Pointers(3), SeekOrigin.Begin)
            ' Read and verify the data.
            '        Dim block() As Byte = bin_Reader.ReadBytes(block_len)
            mDataBlock = bin_Reader.ReadBytes(mDataByteCount)

            If (Not mDataBlock.Length = mDataByteCount) Then
                mValidData = False
                mErrorMessage = "Read Error - Binary Data"
            End If

            bin_Reader.Close()
            ' dgp rev 3/16/2010 Datablock fully read
            mFullRead = True
            RaiseEvent FullDataReadCompleteEvent(Me.Datablock.Length)

        Catch ex As Exception
            mValidData = False
            mErrorMessage = ex.Message

        End Try

    End Sub

    Private mPreviewMode As Boolean = True

    Public Property PreviewMode As Boolean
        Get
            Return mPreviewMode
        End Get
        Set(value As Boolean)
            mPreviewMode = False
        End Set
    End Property

    Private mPreviewSize As Int64 = 100000
    Public Property PreviewSize As Integer
        Get
            Return mPreviewSize
        End Get
        Set(value As Integer)
            mPreviewSize = value
        End Set
    End Property

    Private mIntegerFlag = Nothing
    Public ReadOnly Property IntegerFlag As Boolean
        Get
            If mIntegerFlag Is Nothing Then mIntegerFlag = DataInfo.DataType = "I"
            Return mIntegerFlag
        End Get
    End Property

    Public ReadOnly Property LoadEvents As Integer
        Get
            If PreviewMode Then
                If PreviewSize > DataInfo.TotalCells Then Return DataInfo.TotalCells
                Return PreviewSize
            Else
                Return DataInfo.TotalCells
            End If
        End Get
    End Property

    ' dgp rev 4/15/2010
    Private Function RetrieveParameter(ByVal ParIdx)

        TimingClass.StartTime(String.Format("P{0}", ParIdx))
        Dim Bites((DataInfo.ByteSize) - 1) As Byte
        Dim OffSet As Integer
        Dim mTempArr(LoadEvents - 1) As Double
        If IntegerFlag Then
            For idx = 0 To LoadEvents - 1
                Try
                    OffSet = (DataInfo.ParameterCount * DataInfo.ByteSize * idx) + ((ParIdx - 1) * DataInfo.ByteSize)
                    Buffer.BlockCopy(Datablock, OffSet, Bites, 0, DataInfo.ByteSize)
                    Array.Reverse(Bites)
                    mTempArr(idx) = BitConverter.ToUInt16(Bites, 0)
                Catch ex As Exception

                End Try
            Next
        Else
            For idx = 0 To LoadEvents - 1
                Try
                    OffSet = (DataInfo.ParameterCount * DataInfo.ByteSize * idx) + ((ParIdx - 1) * DataInfo.ByteSize)
                    Buffer.BlockCopy(Datablock, OffSet, Bites, 0, DataInfo.ByteSize)
                    Array.Reverse(Bites)
                    mTempArr(idx) = BitConverter.ToSingle(Bites, 0)
                Catch ex As Exception

                End Try
            Next
        End If
        TimingClass.StopTime(String.Format("P{0}", ParIdx))
        Return mTempArr

    End Function

    ' dgp rev 4/15/2010
    Private Function RetrieveParArrayList(ByVal ParIdx)

        '        If (MyBase.Total > MyBase.PreviewSize) Then Count = MyBase.PreviewSize
        Dim Bites(DataInfo.ByteSize - 1) As Byte
        Dim OffSet As Integer
        If mIntegerFlag Then
            Dim mTempArr As New ArrayList
            For idx = 0 To DataInfo.ParameterCount - 1
                OffSet = (DataInfo.ParameterCount * DataInfo.ByteSize * idx) + ((ParIdx - 1) * DataInfo.ByteSize)
                Buffer.BlockCopy(Datablock, OffSet, Bites, 0, DataInfo.ByteSize)
                Array.Reverse(Bites)
                mTempArr.Add(BitConverter.ToUInt16(Bites, 0))
            Next
            Return mTempArr
        Else
            Dim mTempArr(DataInfo.ParameterCount - 1) As Single
            For idx = 0 To DataInfo.ParameterCount - 1
                OffSet = (DataInfo.ParameterCount * DataInfo.ByteSize * idx) + ((ParIdx - 1) * DataInfo.ByteSize)
                Buffer.BlockCopy(Datablock, OffSet, Bites, 0, DataInfo.ByteSize)
                Array.Reverse(Bites)
                mTempArr(idx) = BitConverter.ToSingle(Bites, 0)
            Next
            Return mTempArr
        End If

    End Function

    Private mParameter = Nothing

    ' dgp rev 4/15/2010
    Public ReadOnly Property Parameter(ByVal idx As UInt16)
        Get
            If mParameter Is Nothing Then
                mParameter = New Hashtable
                mParameter.Add(CStr(idx), RetrieveParameter(idx))
            Else
                If Not mParameter.ContainsKey(CStr(idx)) Then
                    mParameter.Add(CStr(idx), RetrieveParameter(idx))
                End If
            End If
            Return mParameter(CStr(idx))
        End Get
    End Property

    Private mDataInit As FCSFile.DataInit
    Public ReadOnly Property DataInfo As FCSFile.DataInit
        Get
            Return mDataInit
        End Get
    End Property

    Public Sub New(datainit As FCSFile.DataInit)

        mDataInit = datainit

    End Sub

End Class
