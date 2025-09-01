Imports System.IO

Public Class FcsFilePrefix

    Private mFullFileSpec As String
    Public ReadOnly Property FullFileSpec() As String
        Get
            Return mFullFileSpec
        End Get
    End Property

    Public Sub New(file As String)

        mFullFileSpec = file

    End Sub

    Private mVersion As String
    Public ReadOnly Property Version() As String
        Get
            Return mVersion
        End Get
    End Property

    Private mPointerList = Nothing
    Public ReadOnly Property PointerList() As List(Of Integer)
        Get
            If mPointerList Is Nothing Then ExtractPointers()
            Return mPointerList
        End Get
    End Property

    Private m_RevisedPointers(6) As Int32
    Private Sub Copy_Pointers()

        For Idx As Int16 = 0 To 3
            m_RevisedPointers(Idx) = PointerList(Idx)
        Next

    End Sub

    Private Sub ExtractPointers()

        mPointerList = New List(Of Integer)
        Dim offset As Int16 = 10
        ' read in the pointers
        For idx = 0 To 3
            Try
                mPointerList.add(CInt(Fixed.Substring(offset, 8)))
            Catch ex As Exception
                mValidFCSFlag = False
                mStatusMessage = String.Format("Pointer error {0}", ex.Message)
                Return
            End Try
            offset += 8
        Next

    End Sub

    Private mSwapFlag As Boolean = False
    Public Property SwapFlag() As Boolean
        Get
            Return mSwapFlag
        End Get
        Set(ByVal value As Boolean)
            mSwapFlag = value
        End Set
    End Property

    Private mFileName As String
    Public Property FileName() As String
        Get
            Return mFileName
        End Get
        Set(ByVal value As String)
            mFileName = value
        End Set
    End Property

    Private m_fixed_size As Int16 = 59
    Public ReadOnly Property FixedSize As Int16
        Get
            Return m_fixed_size
        End Get
    End Property

    Private mStatusMessage As String = "Valid FCS"
    Public ReadOnly Property StatusMessage
        Get
            Return mStatusMessage
        End Get
    End Property

    Private mFixed = Nothing
    Public ReadOnly Property Fixed
        Get
            If mFixed Is Nothing Then ReadPrefix()
            Return mFixed
        End Get
    End Property

    Private mPrefixString = Nothing
    Public ReadOnly Property PrefixString() As String
        Get
            If mPrefixString Is Nothing Then ReadPrefix()
            Return mPrefixString
        End Get
    End Property

    Private Sub ReadPrefix()
        '        Dim info = New FCS_File(mFullFileSpec)

        SwapFlag = False

        ' make sure file exists
        If Not System.IO.File.Exists(FullFileSpec) Then Exit Sub

        ' retrieve file information
        Dim f_info As New FileInfo(FullFileSpec)

        FileName = f_info.Name
        ' validate length of file
        If (f_info.Length < FixedSize) Then
            mValidFCSFlag = False
            mStatusMessage = "File length is only " + CStr(f_info.Length)
            Return
        End If

        ' open a stream
        Dim sr As StreamReader = Nothing

        Try
            sr = New StreamReader(FullFileSpec)
            ' Do something with sw
        Catch
            mStatusMessage = "Open Error - " + Err.Description
            sr.Close()
            Return
        End Try

        ' read fixed header area
        Dim char_arr(m_fixed_size) As Char

        If (sr.ReadBlock(char_arr, 0, m_fixed_size) < m_fixed_size) Then
            mValidFCSFlag = False
            mStatusMessage = "Read Error - fixed header"
            sr.Close()
            Return
        End If
        sr.Close()

        mFixed = CStr(char_arr)
        mPrefixString = CStr(char_arr)

        ' Is the FCS header valid?
        If (Not mPrefixString.substring(0, 3).ToUpper = "FCS") Then
            mValidFCSFlag = False
            mStatusMessage = "Non FCS file"
            Return
        End If

        Try
            mVersion = mPrefixString.Substring(3, 3)
            Dim info = CSng(mVersion)
            Dim info2 = info
        Catch ex As Exception

        End Try

        mValidFCSFlag = True

    End Sub

    Private mValidFCSFlag = Nothing
    Public ReadOnly Property ValidFCSFlag() As Boolean
        Get
            If mValidFCSFlag Is Nothing Then ReadPrefix()
            Return mValidFCSFlag
        End Get
    End Property

End Class
