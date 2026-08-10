    function confirmDelete(id) {
        Swal.fire({
            title: 'Are you sure?',
            text: "Data will be deleted!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Yes, cancel!',
            cancelButtonText: 'No'
        }).then((result) => {
            if (result.isConfirmed) {
                document.getElementById('delete-form-' + id).submit();
            }
        });
}