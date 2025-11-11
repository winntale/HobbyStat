class TagsInput {
    constructor(options) {
        this.container = container;
        this.input = container.querySelector('.tags-input');
        this.hiddenInput = container.querySelector('input[type="hidden"]');
        this.tagsContainer = container.querySelector('.tags-container');
        this.tags = [];
        
        const existingTags = JSON.parse(this.input.dataset.existingTags || '[]');
        this.availableTags = existingTags.map(tag => typeof tag === 'string' ? tag : tag.name || tag.value);
        
        this.setupEventListeners();
        this.setupAutocomplete();
    }
    
    setupEventListeners() {
        this.input.addEventListener('keydown', (e) => {
            if (e.key === ',' || e.key === 'Enter') {
                e.preventDefault();
                this.addTag();
            } else if (e.key === 'Backspace' && this.input.value === '') {
                this.removeLastTag();
            }
        });
        
        this.input.addEventListener('blur', () => {
            if (this.input.value.trim()) {
                this.addTag();
            }
        });
    }
    
    setupAutocomplete() {
        const datalist = document.createElement('datalist');
        datalist.id = `datalist-${Math.random().toString(36).substr(2, 9)}`;
        
        this.availableTags.forEach(tag => {
            const option = document.createElement('option');
            option.value = tag;
            datalist.appendChild(option);
        });
        
        this.input.setAttribute('list', datalist.id);
        this.container.appendChild(datalist);
    }
    
    addTag() {
        const value = this.input.value.trim();
        if (!value || this.tags.includes(value)) {
            this.input.value = '';
            return;
        }
        
        this.tags.push(value);
        
        if (!this.availableTags.includes(value)) {
            this.availableTags.push(value);
            this.updateAutocomplete();
        }
        
        this.renderTags();
        this.updateHiddenInput();
        this.input.value = '';
    }
    
    removeTag(tagToRemove) {
        this.tags = this.tags.filter(tag => tag !== tagToRemove);
        this.renderTags();
        this.updateHiddenInput();
    }
    
    removeLastTag() {
        if (this.tags.length > 0) {
            this.tags.pop();
            this.renderTags();
            this.updateHiddenInput();
        }
    }
    
    renderTags() {
        this.tagsContainer.innerHTML = '';
        
        this.tags.forEach(tag => {
            const tagElement = document.createElement('span');
            tagElement.className = 'badge bg-primary me-2 mb-2 tag-item';
            tagElement.innerHTML = `
            ${tag}
            <button type="button" class="btn-close btn-close white ms-2"
                    onclick="this.closest('.tags-input-container').tagsInput.removeTag('${tag}')"
                    style="font-size: 0.7em;"></button>
            `;
            this.tagsContainer.appendChild(tagElement);
        });
    }
    
    updateHiddenInput() {
        this.hiddenInput.value = this.tags.join(',');
    }
    
    updateAutocomplete() {
        const datalist = this.container.querySelector('datalist');
        datalist.innerHTML = '';
        
        this.availableTags.forEach(tag => {
            const option = document.createElement('option');
            option.value = tag;
            datalist.appendChild(option);
        });
    }
    
    setTags(tags) {
        this.tags = Array.isArray(tags) ? tags : tags.split(',').map(t => t.trim()).filter(t => t);
        this.renderTags();
        this.updateHiddenInput();
    }
}

document.addEventListener('DOMContentLoaded', function() {
    document.querySelectorAll('.tag-input-container').forEach(container => {
        container.tagsInput = new TagsInput(container);
    });
});