$('.one-carousel').owlCarousel({
    margin: 10,
    loop: true,
    center: true,
    lazyLoad: true,
    autoplay: true,
    autoplayTimeout: 3000,
    autoplayHoverPause: true,
    items: 1,

})
$('.multi-carousel').owlCarousel({
    margin: 15,
     // loop: true,
   // center: true,
  //  lazyLoad: true,
  //  autoplay: true,
/*    autoplayTimeout: 3000,
*/
    //autoplayHoverPause: true,
    dots: false,
    nav: true,
    responsive: {
        0: {
            items: 1,
        },
        768: {
            items: 2,
        },
        1200: {
            items: 3,
        },
        1449: {
            items: 4,
        }
    }
})
$('.team-carousel').owlCarousel({
    margin: 15,
    // loop: true,
  /*  center: true,
    lazyLoad: true,
    autoplay: true,
    autoplayTimeout: 3000,
    autoplayHoverPause: true,*/
    nav: true,
    dots: false,
    responsive: {
        0: {
            items: 1,
        },
        768: {
            items: 2,
        },
        1200: {
            items: 4,
        },
        1440: {
            items: 5,
        }

    }
})
$('.3multi-carousel').owlCarousel({
    margin: 15,
    // loop: true,
  /*  center: true,
    lazyLoad: true,
    autoplay: true,
    autoplayTimeout: 3000,
    autoplayHoverPause: true,*/
    dots: false,
    nav: true,
    responsive: {
        0: {
            items: 1,
        },
        768: {
            items: 2,
        },
        1200: {
            items: 3,
        }
    }
})
$('.three-carousel').owlCarousel({
    margin: 0,
    loop: true,
    center: true,
    lazyLoad: true,
    autoplay: true,
    autoplayTimeout: 3000,
    autoplayHoverPause: true,
    dots: false,
    nav: true,
    responsive: {
        0: {
            items: 1,
        },
        768: {
            items: 2,
        },
        1200: {
            items: 3,
        }
    }
})
$(".view_image").on("click", function (e) {
    var uri = $(this).data("image");
    var url = "/uploads/" + uri;
    $("#view_img_url").attr("src", url);
    $("#view_image").modal("show");
})
$("#online_form").submit(function (e) {
    e.preventDefault(); // ⛔ Stop the form from submitting immediately
    $('#loadingModal').show();

    var site_key = $("#site_key").val();

    grecaptcha.ready(function () {
        try {
            grecaptcha.execute(site_key, { action: 'submit' })
                .then(function (token) {

                    if (!token) {
                        $('#loadingModal').hide();
                        alert('reCAPTCHA failed. Please try again.');
                        return;
                    }

                    // ⚡ Add token to a hidden input so server can verify
                    $("#g-recaptcha-response").val(token);

                    // ✅ All good → submit form manually
                    $("#online_form")[0].submit();
                })
                .catch(function (error) {
                    $('#loadingModal').hide();
                    console.error('reCAPTCHA execution error:', error);
                    alert('Error during reCAPTCHA. Please reload the page.');
                });

        } catch (err) {
            $('#loadingModal').hide();
            console.error('reCAPTCHA exception:', err);
            alert('Unexpected error during reCAPTCHA. Please try again.');
        }
    });
});
$("#sendmessage_form").submit(function(e) {
    e.preventDefault();
    $('#loadingModal').show();
    var site_key = $("#site_key").val();
    
    grecaptcha.ready(function () {
        try {
            grecaptcha.execute(site_key, { action: 'submit' }).then(function (token) {
                if (!token) {
                    $('#loadingModal').hide();
                    alert('reCAPTCHA failed. Please try again.');
                    return;
                }
                $('#recaptcha_token').val(token);
                var post_url = $("#sendmessage_form").attr("action"); //get form action url
                var form_data = $("#sendmessage_form").serialize();
                $.ajax({
                    type: "POST",
                    url: post_url,
                    data: form_data,
                    dataType: "text",
                    success: function (msg) {
                        var rep = JSON.parse(msg);
                        $('#loadingModal').hide();
                        if (rep.status) {

                            swal({
                                title: "Thank you!",
                                text: rep.message,
                                icon: "success",
                            });
                            $('#sendmessage_form')[0].reset();
                        } else {

                            swal({
                                title: "Error",
                                text: rep.message,
                                icon: "error",
                            });
                            $('#sendmessage_form')[0].reset();
                        }

                    }
                });
            }).catch(function (error) {
                $('#loadingModal').hide();
                console.error('reCAPTCHA execution error (caught in .catch):', error);
                alert('Error during reCAPTCHA. Please reload the page.');
            });
        } catch (err) {
            $('#loadingModal').hide();
            console.error('reCAPTCHA execution exception:', err);
            alert('Unexpected error during reCAPTCHA. Please try again.');
        }
    });
    
})

$("body").on("click", "#btnUpload", function () {
    var allowedFiles = [".doc", ".docx", ".pdf"];
    var fileUpload = $("#customFile");
    var regex = new RegExp("([a-zA-Z0-9\s_\\.\-:])+(" + allowedFiles.join('|') + ")$");
    if (!regex.test(fileUpload.val().toLowerCase())) {
         swal({
            title: "Fail!",
             text: "You can only upload PDF or Word Documents",
            icon: "error",
        });
        return false;
    }
   
    return true;
});
