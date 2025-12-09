

var table = $(".dt-responsive").DataTable({

    // "ordering": false
});

$("#langform").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            $("#myModal").modal("hide");
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
$("#changepass_form").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    $('#changepass_form')[0].reset();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
function editItem(Id) {
    $.ajax({
        type: "POST",
        url: '/admin/dashboard/get',
        data: {Id:Id},
        success: function (data) {
            $("#langform #id").val(data.data.id);
            $("#langform #langid").val(data.data.langId);
            $("#langform #langtext").val(data.data.langText);
            $("#myModal").modal("show");           
        }
    });
}
function deleteItem(Id) {
        swal({
            title: "Are you sure?",
            text: "Do you want to remove this record?",
            icon: "warning",
            buttons: true,
            dangerMode: true,
            buttons: ["Cancel", "Yes"],
        })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                     type: "POST",
                    url: '/admin/dashboard/delete',
                     data: { Id, Id },
                     success: function (rep) {
                         if (rep.status == 1) {
                             swal({
                                 title: "Success!",
                                 text: rep.message,
                                 icon: "success",
                             }).then((result) => {
                                 location.reload();
                             });
                         } else {
                             swal({
                                 title: "Fail!",
                                 text: rep.message,
                                 icon: "error",
                             });
                         }
                     }
                 });
            }
        });
    
}

$("#socialform").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            $("#socialModal").modal("hide");
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
function editSocial(Id) {
    $.ajax({
        type: "POST",
        url: '/admin/social/get',
        data: { Id, Id },
        success: function (data) {
            $("#socialform #id").val(data.data.id);
            $("#socialform #socialid").val(data.data.socialId);
            $("#socialform #socialurl").val(data.data.socialUrl);
            $("#socialModal").modal("show");
        }
    });
}
function deleteSocial(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/social/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}


function deleteNew(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/newes/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}

function deleteEvent(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/events/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteVision(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/Visions/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteDetailDivision(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/section/detail/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteWhatToDoDetail(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/whattodo/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}

function deleteHistory(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/histories/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deletePhilosophy(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/philosophies/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteTeam(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
    .then((willDelete) => {
        if (willDelete) {
            $.ajax({
                type: "POST",
                url: '/admin/teams/delete',
                data: { Id, Id },
                success: function (rep) {
                    if (rep.status == 1) {
                        swal({
                            title: "Success!",
                            text: rep.message,
                            icon: "success",
                        }).then((result) => {
                            location.reload();
                        });
                    } else {
                        swal({
                            title: "Fail!",
                            text: rep.message,
                            icon: "error",
                        });
                    }
                }
            });
        }
    });

}

function deleteDivision(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/divisions/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteForm(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/forms/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteFormSection(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/forms/section/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteFormElement(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/forms/element/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}


function deleteSlider(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/slider/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteGallery(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/galleries/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
function deleteGalleryDetail(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancel", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/galleries/detail/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}

