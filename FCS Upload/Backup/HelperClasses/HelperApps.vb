Imports Microsoft.Win32

Public Class HelperApps

    ' dgp rev 12/3/09 CSDiff helper info
    Private Shared mCSDiff
    Private Shared mCSDiff_ExePath As String = "Software\ComponentSoftware\CSDiff"
    Private Shared mTextPad
    Private Shared mCSDiff_BaseSpec
    Private Shared mCSDiff_CompSpec

    ' dgp rev 12/3/09
    Public Shared Property CSDiff_BaseSpec As String
        Get
            Return mCSDiff_BaseSpec
        End Get
        Set(ByVal value As String)
            mCSDiff_BaseSpec = value
        End Set
    End Property

    ' dgp rev 12/3/09
    Public Shared Property CSDiff_CompSpec As String
        Get
            Return mCSDiff_CompSpec
        End Get
        Set(ByVal value As String)
            mCSDiff_CompSpec = value
        End Set
    End Property


    Private Shared mCSDiff_ErrFlg As Boolean = False

    ' dgp rev 9/28/07 
    Private Sub Compare_CSDiff(ByVal PathA As String, ByVal PathB As String)

        Dim exe_path As String = "Software\ComponentSoftware\CSDiff"
        Dim RegKey As RegistryKey
        RegKey = Registry.CurrentUser.OpenSubKey(exe_path, True)
        Dim CSDiff_Path As String = RegKey.GetValue("CSDiffPath")

        RegKey = Registry.CurrentUser.OpenSubKey("Software\ComponentSoftware\CSDiff\HistoryCombo", True)

        PathA = System.IO.Path.Combine(PathA, "PRO")
        PathB = System.IO.Path.Combine(PathB, "PRO")

        RegKey.SetValue("CSDiffBaseFolder", PathA)
        RegKey.SetValue("CSDiffComparedFolder", PathB)

        Process.Start(System.IO.Path.Combine(CSDiff_Path, "CSDiff.exe"))

    End Sub

    ' dgp rev 4/26/07 Get the Diff between VB6
    Public Shared Sub Compare_CSDiff(ByVal BaseSpec, ByVal CompSpec)

        mCSDiff_ErrFlg = True
        Try

            Dim exe_path As String = "Software\ComponentSoftware\CSDiff"
            Dim RegKey As RegistryKey
            RegKey = Registry.CurrentUser.OpenSubKey(exe_path, True)
            If RegKey Is Nothing Then Return

            Dim CSDiff_Path As String = RegKey.GetValue("CSDiffPath")

            RegKey = Registry.CurrentUser.OpenSubKey("Software\ComponentSoftware\CSDiff\HistoryCombo", True)
            RegKey.SetValue("CSDiffBaseFile", BaseSpec)
            RegKey.SetValue("CSDiffComparedFile", CompSpec)
            RegKey.SetValue("CSDiffBaseFolder", BaseSpec)
            RegKey.SetValue("CSDiffComparedFolder", CompSpec)

            RegKey = Registry.CurrentUser.OpenSubKey("Software\ComponentSoftware\CSDiff", True)
            RegKey.SetValue("CSDiffFileTypes", "*.pro")
            Process.Start(System.IO.Path.Combine(CSDiff_Path, "CSDiff.exe"))

        Catch ex As Exception
            mCSDiff_ErrFlg = True
            Return
        End Try

        mCSDiff_ErrFlg = False
        Return

    End Sub



End Class
