import { bindForm } from '../api.js';

const form = document.getElementById('contact-form');
const done = document.getElementById('contact-done');
const dormitory = document.getElementById('dormitory-fields');


function selectTopic(topic) {
    form.elements.Topic.value = topic;
    document.getElementById('topic-hint').textContent = form.querySelector('[name="Topic"]:checked').dataset.hint;
    dormitory.hidden = dormitory.disabled = topic !== 'NewDormitory';
}


form.addEventListener('change', event => {
    if (event.target.name === 'Topic') {
        selectTopic(event.target.value);
    }
});

document.getElementById('contact-clear').addEventListener('click', () => {
    const topic = form.elements.Topic.value;
    form.reset();
    selectTopic(topic);
    form.querySelector('.field__control:enabled').focus();
});

document.getElementById('contact-again').addEventListener('click', () => {
    done.hidden = true;
    form.hidden = false;
    form.reset();
    selectTopic('Other');
    form.elements.FullName.focus();
});

bindForm(form, {
    onSuccess: () => {
        document.getElementById('contact-address').textContent = form.elements.Email.value;
        form.hidden = true;
        done.hidden = false;
        done.focus();
    }
});

if (new URLSearchParams(location.search).get('konu') === 'yurt') {
    selectTopic('NewDormitory');
}
