Public Class ClickOnceInfo

    Private mCurrentClickOnce = Nothing
    Public ReadOnly Property CurrentClickOnce() As List(Of String)
        Get
            If mCurrentClickOnce Is Nothing Then ScanDesktop()
            Return mCurrentClickOnce
        End Get
    End Property

    Private mAvailableClickOnceUNCs = Nothing
    Public ReadOnly Property AvailableClickOnceUNCs() As List(Of String)
        Get
            If mAvailableClickOnceUNCs Is Nothing Then
                mAvailableClickOnceUNCs = AppsModel.ServerApps.ServerAppsList
            End If
            Return mAvailableClickOnceUNCs
        End Get
    End Property

    Private Sub GetArchives()

        Try
            mAllArchives = New List(Of String)
            For Each item As String In CurrentClickOnce
                If item.ToLower.Contains("archive") Then mAllArchives.Add(item)
            Next
        Catch ex As Exception

        End Try

    End Sub


    Private Sub GetTrackers()

        Try
            mAllTrackers = New List(Of String)
            For Each item As String In CurrentClickOnce
                If item.ToLower.Contains("tracker") Then mAllTrackers.Add(item)
            Next
        Catch ex As Exception

        End Try

    End Sub

    Private mIconPathReady = Nothing
    Public ReadOnly Property IconPathReady() As Boolean
        Get
            If mIconPathReady Is Nothing Then EstablishIconPath()
            Return mIconPathReady
        End Get
    End Property

    Private Sub EstablishIconPath()

        mIconPath = System.Environment.GetEnvironmentVariable("APPDATA")
        mIconPath = System.IO.Path.Combine(mIconPath, "Flow Control")
        mIconPath = System.IO.Path.Combine(mIconPath, "ClickOnce")
        Try
            If HelperClasses.Utility.Create_Tree(mIconPath) Then
                mIconPathReady = True
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private mIconPath = Nothing
    Public ReadOnly Property IconPath As String
        Get
            If mIconPath Is Nothing Then EstablishIconPath()
            Return mIconPath
        End Get
    End Property

    Public Sub RemoveArchiveIcons()

        For Each item In AllArchives
            If IconPathReady Then
                Dim originalname = System.IO.Path.GetFileName(item)
                Dim path = System.IO.Path.GetDirectoryName(item)
                Try
                    System.IO.File.Move(item, System.IO.Path.Combine(IconPath, originalname))

                Catch ex As Exception

                End Try
            End If
        Next

    End Sub

    Public Sub RemoveTrackerIcons()

        For Each item In AllTrackers
            If IconPathReady Then
                Dim originalname = System.IO.Path.GetFileName(item)
                Dim path = System.IO.Path.GetDirectoryName(item)
                Try
                    System.IO.File.Move(item, System.IO.Path.Combine(IconPath, originalname))

                Catch ex As Exception

                End Try
            End If
        Next

    End Sub

    Private mAllArchives = Nothing
    Public ReadOnly Property AllArchives() As List(Of String)
        Get
            If mAllArchives Is Nothing Then GetArchives()
            Return mAllArchives
        End Get
    End Property


    Private mAllTrackers = Nothing

    Public Sub New()

    End Sub

    Public ReadOnly Property AllTrackers() As List(Of String)
        Get
            If mAllTrackers Is Nothing Then GetTrackers()
            Return mAllTrackers
        End Get
    End Property

    Public Sub ScanDesktop()

        Try
            mCurrentClickOnce = New List(Of String)
            For Each item As String In System.IO.Directory.GetFiles(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory))
                Dim info = item
                If item.Contains("appref-ms") Then mCurrentClickOnce.Add(item)
            Next
            For Each item As String In System.IO.Directory.GetFiles(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory))
                Dim info = item
                If item.Contains("appref-ms") Then mCurrentClickOnce.Add(item)
            Next

        Catch ex As Exception

        End Try

    End Sub


End Class
