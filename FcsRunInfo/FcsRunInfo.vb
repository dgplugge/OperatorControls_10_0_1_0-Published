Imports System.Security.Cryptography

Public Class FcsRunInfo

    Private mFullRunPath As String
    Public ReadOnly Property FullRunPath() As String
        Get
            Return mFullRunPath
        End Get
    End Property

    Public Class FcsFileInfoComparer
        Implements IComparer(Of FcsFileInfo.FcsFileInfo)

        Public Function Compare(x As FcsFileInfo.FcsFileInfo, y As FcsFileInfo.FcsFileInfo) As Integer Implements IComparer(Of FcsFileInfo.FcsFileInfo).Compare

            If x.BeginTime > y.BeginTime Then Return 1
            If x.BeginTime < y.BeginTime Then Return -1
            If x.BeginTime = y.BeginTime Then Return 0
            Return -1

        End Function
    End Class

    Private Sub ScanFiles()

        mFcsFileInfoList = New List(Of FcsFileInfo.FcsFileInfo)
        For Each item In System.IO.Directory.GetFiles(FullRunPath)
            mFcsFileInfoList.add(New FcsFileInfo.FcsFileInfo(item))
        Next

    End Sub

    Private mFcsFileInfoList = Nothing
    Public ReadOnly Property FcsFileInfoList() As List(Of FcsFileInfo.FcsFileInfo)
        Get
            If mFcsFileInfoList Is Nothing Then ScanFiles()
            Return mFcsFileInfoList
        End Get
    End Property

    Private mFcsFileSortList = Nothing
    Public ReadOnly Property FcsFileSortList() As List(Of FcsFileInfo.FcsFileInfo)
        Get
            If mFcsFileSortList Is Nothing Then
                mFcsFileSortList = FcsFileInfoList
                mFcsFileSortList.Sort(New FcsFileInfoComparer)
            End If
            Return mFcsFileSortList
        End Get
    End Property

    Private Sub ValidateRun()

        mValid = False
        If Not FcsFileInfoList.Count = 0 Then
            For Each item In FcsFileInfoList
                If item.ValidFCSFlag Then
                    mValid = True
                    Exit Sub
                End If
            Next
        End If

    End Sub

    Private mValid = Nothing
    Public ReadOnly Property Valid() As Boolean
        Get
            If mValid Is Nothing Then ValidateRun()
            Return mValid
        End Get
    End Property

    Private Sub ExtractFirstValidFcsRun()

        For Each item In FcsFileInfoList

            If item.ValidFCSFlag Then
                mFirstValidFcsRun = item
                Exit Sub
            End If
        Next

    End Sub

    Private mFirstValidFcsRun = Nothing
    Public ReadOnly Property FirstValidFcsRun() As FcsFileInfo.FcsFileInfo
        Get
            If mFirstValidFcsRun Is Nothing Then ExtractFirstValidFcsRun()
            Return mFirstValidFcsRun
        End Get
    End Property

    Private Sub ExtractMachine()

        Dim key As String
        mRunMachine = "Cytometer"
        If (FirstValidFcsRun.ValidFCSFlag) Then
            key = "$CYT"
            If (Not FirstValidFcsRun.FcsFileHeader.Header(key) = "") Then mRunMachine = FirstValidFcsRun.FcsFileHeader.Header(key)
            key = "CYTNUM"
            If (Not FirstValidFcsRun.FcsFileHeader.Header(key) = "") Then mRunMachine = FirstValidFcsRun.FcsFileHeader.Header(key)
            key = "CYTSN"
            If (Not FirstValidFcsRun.FcsFileHeader.Header(key) = "") Then mRunMachine = FirstValidFcsRun.FcsFileHeader.Header(key)
        End If

    End Sub

    Private mRunMachine = Nothing
    Public ReadOnly Property RunMachine() As String
        Get
            If mRunMachine Is Nothing Then ExtractMachine()
            Return mRunMachine
        End Get
    End Property

    Private mRunDateTime = Nothing
    Public ReadOnly Property RunDateTime() As DateTime
        Get
            If mRunDateTime Is Nothing Then CalcDateTime()
            Return mRunDateTime
        End Get
    End Property

    Private mRunTimeString = Nothing
    Public ReadOnly Property RunTimeString() As String
        Get
            If mRunTimeString Is Nothing Then
                mRunTimeString = Format(RunDateTime.TimeOfDay, "hh!mm")
                'Dim tmp = RunDateTime.TimeOfDay.ToString.Split(":")
                'mRunTimeString = String.Format("{0}!{1}", tmp(0), tmp(1))
            End If
            Return mRunTimeString
        End Get
    End Property


    Public Sub CalcDateTime()

        mValid = False
        If Not FcsFileInfoList.Count = 0 Then
            FcsFileInfoList.Sort(New FcsFileInfoComparer)
            '            mRunDateTimeX = FcsFileInfoList(0).BeginTime
            mRunDateTime = FcsFileInfoList(0).BeginTime
            mRunDeltaTime = FcsFileInfoList(FcsFileInfoList.Count - 1).EndTime - FcsFileInfoList(0).BeginTime

        End If

    End Sub

    Private mRunDeltaTime = Nothing
    Public ReadOnly Property RunDeltaTime() As TimeSpan
        Get
            If mRunDeltaTime Is Nothing Then CalcDateTime()
            Return mRunDeltaTime
        End Get
    End Property


    Private Sub ExtractUserRun()

        If FirstValidFcsRun.FcsFileHeader.Header.ContainsKey("EXPERIMENT NAME") And FirstValidFcsRun.FcsFileHeader.Header.ContainsKey("$SRC") Then
            mRunUser = FirstValidFcsRun.FcsFileHeader.Header("EXPERIMENT NAME")
            mRxxxxx = FirstValidFcsRun.FcsFileHeader.Header("$SRC")
            mUserRunFlag = True
        Else
            mRunUser = ""
            mRxxxxx = ""
            mUserRunFlag = False
        End If

    End Sub

    Private mRunUser = Nothing
    Public ReadOnly Property RunUser() As String
        Get
            If mRunUser Is Nothing Then ExtractUserRun()
            Return mRunUser
        End Get
    End Property

    Private mRunNum = Nothing
    Public ReadOnly Property RunNum() As Integer
        Get
            If mRunNum Is Nothing Then
                mRunNum = -1
                If Rxxxxx.ToLower.Substring(0, 1) = "r" Then
                    Try
                        mRunNum = CInt(Rxxxxx.Substring(1))
                    Catch ex As Exception
                        mRunNum = -1
                    End Try
                End If
            End If
            Return mRunNum
        End Get
    End Property


    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            If mRxxxxx Is Nothing Then ExtractUserRun()
            Return mRxxxxx
        End Get
    End Property

    Private mUserRunFlag = Nothing
    Public ReadOnly Property UserRunFlag() As Boolean
        Get
            If mUserRunFlag Is Nothing Then ExtractUserRun()
            Return mUserRunFlag
        End Get
    End Property

    Private Sub ExtractUniqueName()

        mUniqueRunName = String.Format("{0}_{1}_{2}", RunMachine, Format(RunDateTime, "MMM-dd-yyyy"), RunTimeString)
        If UserRunFlag Then
            mUniqueRunName = String.Format("{0}_{1}_{2}", mUniqueRunName, RunUser, Rxxxxx)
        End If

    End Sub

    Private mUniqueRunName = Nothing
    Public ReadOnly Property UniqueRunName() As String
        Get
            If mUniqueRunName Is Nothing Then ExtractUniqueName()
            Return mUniqueRunName
        End Get
    End Property

    Private mMD5Hash As New MD5CryptoServiceProvider
    Public Property MD5Hash() As MD5CryptoServiceProvider
        Get
            Return mMD5Hash
        End Get
        Set(ByVal value As MD5CryptoServiceProvider)
            mMD5Hash = value
        End Set
    End Property

    Private mExperDiskSpace = Nothing
    Public ReadOnly Property ExperDiskSpace() As Double
        Get
            If mExperDiskSpace Is Nothing Then CalcFullChecksum()
            Return mExperDiskSpace
        End Get
    End Property

    Private Sub CalcRetroChecksum()

        mRunRetroCheckSumList = New List(Of String)

        For Each item In FcsFileSortList
            Dim fcsfilespec = item.FullFileSpec
            Dim CurFcsFile = New FcsFileInfo.FCS_File(fcsfilespec)
            If CurFcsFile.ValidData Then

                Dim ByteTallyArray = New Byte() {}

                Dim fi = New IO.FileInfo(fcsfilespec)
                Dim LastFcsBlocks = CurFcsFile.Datablock
                Dim addedbytes = MD5Hash.ComputeHash(LastFcsBlocks)
                Dim length = ByteTallyArray.Length + addedbytes.Length
                Dim tmp = New Byte(length - 1) {}
                ByteTallyArray.CopyTo(tmp, 0)
                addedbytes.CopyTo(tmp, ByteTallyArray.Length)
                ByteTallyArray = tmp

                Dim bite As Byte
                '                Dim NewChecksum = MD5Hash.ComputeHash(ByteTallyArray)

                'For Each bite In NewChecksum
                '    mRunRetroCheckSum = mRunRetroCheckSum + (String.Format("{0:X2}", bite))
                'Next

                mRunRetroCheckSum = ""
                For Each bite In ByteTallyArray
                    mRunRetroCheckSum = mRunRetroCheckSum + (String.Format("{0:X2}", bite))
                Next

                mRunRetroCheckSum = ""
                For Each bite In ByteTallyArray
                    mRunRetroCheckSum = mRunRetroCheckSum + (String.Format("{0:X1}", bite))
                Next
                mRunRetroCheckSumList.add(mRunRetroCheckSum)

            End If
        Next

        If mRunRetroCheckSumList.count = 0 Then
            mRunRetroCheckSum = ""
        ElseIf mRunRetroCheckSumList.count = 1 Then
            mRunRetroCheckSum = mRunRetroCheckSumList(0)
        Else
            mRunRetroCheckSum = mRunRetroCheckSumList(1)
        End If

    End Sub


    Private Sub CalcQuickChecksum()

        mRunQuickCheckSum = ""
        Dim ByteTallyArray = New Byte() {}
        For Each fcsfilespec In System.IO.Directory.GetFiles(FullRunPath)
            Dim CurFcsFile = New FcsFileInfo.FCS_File(fcsfilespec)
            If CurFcsFile.ValidData Then
                Dim fi = New IO.FileInfo(fcsfilespec)
                Dim LastFcsBlocks = CurFcsFile.LastFastDataBytes
                Dim addedbytes = MD5Hash.ComputeHash(LastFcsBlocks)
                Dim length = ByteTallyArray.Length + addedbytes.Length
                Dim tmp = New Byte(length - 1) {}
                ByteTallyArray.CopyTo(tmp, 0)
                addedbytes.CopyTo(tmp, ByteTallyArray.Length)
                ByteTallyArray = tmp
            End If
        Next
        Dim bite As Byte
        Dim NewChecksum = MD5Hash.ComputeHash(ByteTallyArray)
        For Each bite In NewChecksum
            mRunQuickCheckSum = mRunQuickCheckSum + (String.Format("{0:X2}", bite))
        Next

    End Sub

    Private mRunRetroCheckSumList = Nothing
    Public ReadOnly Property RunRetroCheckSumList() As List(Of String)
        Get
            If mRunRetroCheckSumList Is Nothing Then CalcRetroChecksum()
            Return mRunRetroCheckSumList
        End Get
    End Property


    Private mRunRetroCheckSum = Nothing
    Public ReadOnly Property RunRetroCheckSum() As String
        Get
            If mRunRetroCheckSum Is Nothing Then CalcRetroChecksum()
            Return mRunRetroCheckSum
        End Get
    End Property


    Private mRunQuickCheckSum = Nothing
    Public ReadOnly Property RunQuickCheckSum() As String
        Get
            If mRunQuickCheckSum Is Nothing Then CalcQuickChecksum()
            Return mRunQuickCheckSum
        End Get
    End Property


    Private Sub CalcFullChecksum()

        mRunFullCheckSum = ""
        mExperDiskSpace = 0
        Dim ByteTallyArray = New Byte() {}
        For Each fcsfilespec In System.IO.Directory.GetFiles(FullRunPath)
            Dim CurFcsFile = New FcsFileInfo.FCS_File(fcsfilespec)
            If CurFcsFile.ValidData Then
                Dim fi = New IO.FileInfo(fcsfilespec)
                mExperDiskSpace += (fi.Length / 1024 / 1024)
                Dim LastFcsBlocks = CurFcsFile.Datablock
                Dim addedbytes = MD5Hash.ComputeHash(LastFcsBlocks)
                Dim length = ByteTallyArray.Length + addedbytes.Length
                Dim tmp = New Byte(length - 1) {}
                ByteTallyArray.CopyTo(tmp, 0)
                addedbytes.CopyTo(tmp, ByteTallyArray.Length)
                ByteTallyArray = tmp
            End If
        Next
        mExperDiskSpace = Math.Round(mExperDiskSpace, 2)
        Dim bite As Byte
        Dim NewChecksum = MD5Hash.ComputeHash(ByteTallyArray)
        For Each bite In NewChecksum
            mRunFullCheckSum = mRunFullCheckSum + (String.Format("{0:X2}", bite))
        Next

    End Sub


    Private mRunFullCheckSum = Nothing
    Public ReadOnly Property RunFullCheckSum() As String
        Get
            If mRunFullCheckSum Is Nothing Then CalcFullChecksum()
            Return mRunFullCheckSum
        End Get
    End Property

    Public Sub New(path As String)

        mFullRunPath = path.Trim

        mValid = System.IO.Directory.Exists(mFullRunPath)

        If mValid Then CalcDateTime()

    End Sub

End Class


