' author:   Donald G Plugge
' date:     6/16/08
' purpose:  Class for exporting PVW graphics to other applications
Imports System.IO
Imports System.Collections.Specialized
Imports Microsoft.Office.Core
Imports PowerPointMe = Microsoft.Office.Interop.PowerPoint

Public Class ExportPVW

    ' dgp rev 7/18/08 Rows and Cols in PowerPoint
    Private Shared mRows As Integer = 3
    Private Shared mCols As Integer = 4

    Public Shared Property Rows() As Integer
        Get
            Return mRows
        End Get
        Set(ByVal value As Integer)
            mRows = value
        End Set
    End Property
    Public Shared Property Cols() As Integer
        Get
            Return mCols
        End Get
        Set(ByVal value As Integer)
            mCols = value
        End Set
    End Property

    Public Shared TFile As String
    Public Shared Message As String

    Private Shared mHPos As Integer
    Private Shared mWPos As Integer

    ' The Export2PPT program grabs the EMF file created by
    ' Flow Control and places it into PowerPoint

    Public Shared Function ToPPT(ByVal file As String) As Boolean

        Dim orig_width As Integer
        Dim orig_height As Integer
        Dim frm_width As Integer
        Dim frm_height As Integer
        Dim crop_factor As Single
        Dim ratio_width As Single
        Dim ratio_height As Single
        Dim ratio_aspect As Single

        ToPPT = False ' assume false

        If (System.IO.File.Exists(file)) Then

            ' Start PowerPoint.

            Dim ppObj As New PowerPointMe.Application
            '            Dim ppApp As Microsoft.Office.Interop.PowerPoint.Application
            '            ppApp = CreateObject("Powerpoint.Application")

            Dim ppObjSlide As PowerPointMe.Slide
            Dim ppObjShape As PowerPointMe.Slide
            Dim ppObjPres As PowerPointMe.Presentation

            '            Dim ppSlide As Microsoft.Office.Interop.PowerPoint.Slide
            '            Dim ppShape As Microsoft.Office.Interop.PowerPoint.Shape
            Dim ext As String

            ' Make it visible.
            ppObj.Visible = True

            ' Add a new presentation if needed.
            '            Dim ppPres As Microsoft.Office.Interop.PowerPoint.Presentation
            If (ppObj.Presentations.Count > 0) Then
                ppObjPres = ppObj.ActivePresentation
            Else
                ppObjPres = ppObj.Presentations.Add(MsoTriState.msoTrue)
            End If

            ' Add a new slide if needed
            If (ppObjPres.Slides.Count = 0) Then
                ppObjSlide = ppObjPres.Slides.Add(1, ppObj.ppObjSlideLayout.ppLayoutBlank)
            Else
                ppObjSlide = ppObjPres.Slides(ppObjPres.Slides.Count)
                If (ppObjSlide.Shapes.Count >= Cols * Rows) Then
                    ppObjSlide = ppObjPres.Slides.Add(ppObjPres.Slides.Count + 1, ppObj.PpSlideLayout.ppLayoutBlank)
                    ppObjPres.Slides.Range(ppObjPres.Slides.Count).Select()
                End If
            End If

            frm_height = ppObjPres.PageSetup.SlideHeight / (Rows)
            frm_width = ppObjPres.PageSetup.SlideWidth / (Cols)

            mHPos = (ppObjSlide.Shapes.Count \ (Cols)) * frm_height
            mWPos = (ppObjSlide.Shapes.Count Mod Cols) * frm_width

            If (System.IO.File.Exists(file)) Then
                ' extension tells PPT what type of type is being added
                ext = System.IO.Path.GetExtension(file)
                ' add picture shape to slide
                ppObjSlide.Shapes.AddPicture(FileName:=file, LinkToFile:=MsoTriState.msoFalse, _
                    SaveWithDocument:=MsoTriState.msoTrue, Left:=mWPos, Top:=mHPos)
                ppObjShape = ppObjSlide.Shapes(ppObjSlide.Shapes.Count)
                ' cropping factor to hide bottom of graphics
                crop_factor = 0.22
                ' if EMF then crop the bottom
                If (ext = "emf1") Then
                    crop_factor = 0.38
                    ppObjShape.PictureFormat.CropBottom = ppObjShape.Height * crop_factor
                End If
                If (ext = "emf2") Then
                    ppObjShape.PictureFormat.CropBottom = ppObjShape.Height * crop_factor
                End If
                ' scale the shape to fit on the page properly
                orig_width = ppObjShape.Width
                orig_height = ppObjShape.Height

                ratio_width = 1
                ratio_height = 1
                ' Is width greater than height
                If (orig_width > frm_width) Then
                    ratio_width = frm_width / orig_width
                End If
                If (orig_height > frm_height) Then
                    ratio_height = frm_height / orig_height
                End If
                ' Create scale ratio
                ratio_aspect = ratio_width
                If (ratio_height < ratio_width) Then ratio_aspect = ratio_height
                ppObjShape.Width = ppObjShape.Width * ratio_aspect

                ToPPT = True

            End If

        Else

            Message = "No file found " & file
            MsgBox(Message)

        End If

    End Function


End Class
