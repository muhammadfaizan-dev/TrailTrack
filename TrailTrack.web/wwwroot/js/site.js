// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ready(function () {
    // Hide Return Date wrapper initially
    $('#returnDateWrapper').hide();

    $('.btn-toggle').click(function () {
        var type = $(this).data('type');

        if (type !== 'group') {
            $('.btn-toggle').removeClass('active');
            $(this).addClass('active');
        }

        if (type === 'roundtrip') {
            // Adjust column widths to allow return date layout integration
            $('#fromWrapper').removeClass('col-md-3').addClass('col-md-2');
            $('#toWrapper').removeClass('col-md-3').addClass('col-md-2');
            $('#deptDateWrapper').removeClass('col-md-3').addClass('col-md-2');
            $('#btnWrapper').removeClass('col').addClass('col-md-2');

            $('#returnDateWrapper').fadeIn(250);
        }
        else if (type === 'oneway') {
            $('#returnDateWrapper').fadeOut(150, function () {
                // Restore columns standard width back to default
                $('#fromWrapper').removeClass('col-md-2').addClass('col-md-3');
                $('#toWrapper').removeClass('col-md-2').addClass('col-md-3');
                $('#deptDateWrapper').removeClass('col-md-2').addClass('col-md-3');
                $('#btnWrapper').removeClass('col-md-2').addClass('col');
            });
        }
    });
});