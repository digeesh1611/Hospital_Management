document.addEventListener('DOMContentLoaded', function(){
  // Close checkbox-based role panel when any role link is clicked
  var links = document.querySelectorAll('.role-list a');
  links.forEach(function(a){
    a.addEventListener('click', function(){
      var cb = document.getElementById('roleCheckbox');
      if(cb) cb.checked = false;
    });
  });
});
