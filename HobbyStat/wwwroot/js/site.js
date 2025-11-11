// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener('DOMContentLoaded', function(){
    const detailsButtons = document.querySelectorAll('.btn-hobby-details');
    const modal = new bootstrap.Modal(document.getElementById('hobbyDetailsModal'));
    const content = document.getElementById('hobbyDetailsContent');
    
    detailsButtons.forEach(btn => {
        btn.addEventListener('click', function(event) {
            event.preventDefault();
            const url = this.getAttribute('data-url');
            
            content.innerHTML = `<div class="text-center py-5"><div class="spinner-border text-primary" role="status"></div></div>`;
            modal.show();
            
            fetch(url)
                .then(response => response.text())
                .then(html => {
                    content.innerHTML = html;
                })
                .catch(() => {
                    content.innerHTML = `<div class="alert alert-danger">Error loading details.</div>`;
                });
        });
    });
});