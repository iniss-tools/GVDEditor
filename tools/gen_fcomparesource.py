"""Okno vyberu, s cim porovnat otvoreny grafikon: GVDEditor/UI/Compare/FCompareSource.Designer.cs, .resx, .cs.resx.
Navrh pri Segoe UI 9 (7x15).

Generator okien formgen.py je v GVXEditor/tools (repozitare su vedla seba ako v INISSTools). Okno vzniklo tymto
skriptom; kym sa Designer.cs neupravi rucne, zmeny patria sem a okno sa vygeneruje znova.
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', '..', 'GVXEditor', 'tools'))
from formgen import control, generate

OUT = os.path.join(HERE, '..', 'GVDEditor', 'UI', 'Compare')
EH = 'System.EventHandler'
P = 'System.Drawing.Point'
S = 'System.Drawing.Size'


def at(x, y, w, h, index, anchor=None, autosize=False):
    res = {'Location': (f'{x}, {y}', P), 'Size': (f'{w}, {h}', S), 'TabIndex': (str(index), 'int')}
    if anchor:
        res['Anchor'] = (anchor, 'Anchor')
    if autosize:
        res['AutoSize'] = ('True', 'bool')
    return res


def radio(name, text, y, index, checked=False):
    code = ['Checked = true;', 'TabStop = true;'] if checked else []
    return control('ExControls.ExRadioButton', name, text=text, code=code, events=[('CheckedChanged', EH, 'Source_CheckedChanged')],
                   res=at(12, y, 200, 19, index, autosize=True))


TLR = 'Top, Left, Right'

children = [
    control('System.Windows.Forms.Label', 'lTitle', text=('Porovnať otvorený grafikon s:', 'Porovnat otevřený grafikon s:'),
            res=at(9, 12, 180, 15, 0, autosize=True)),
    radio('rbSaved', ('uloženým stavom (bez neuložených zmien)', 'uloženým stavem (bez neuložených změn)'), 38, 1, checked=True),
    radio('rbGrafikon', ('iným grafikonom tejto inštalácie:', 'jiným grafikonem této instalace:'), 66, 2),
    control('ExControls.ExComboBox', 'cboGrafikon', code=['DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;', 'FormattingEnabled = true;'],
            res=at(30, 89, 470, 23, 3, TLR)),
    radio('rbFolder', ('grafikonom z priečinka (iná inštalácia alebo záloha):', 'grafikonem ze složky (jiná instalace nebo záloha):'), 124, 4),
    control('ExControls.ExTextBox', 'tbFolder', res=at(30, 147, 434, 23, 5, TLR)),
    control('ExControls.ExButton', 'bBrowse', text=('...', '...'), events=[('Click', EH, 'bBrowse_Click')], res=at(470, 146, 30, 25, 6, 'Top, Right')),
    control('ExControls.ExCheckBox', 'cboxSettings', text=('Porovnať aj nastavenia stanice (koľaje, dopravcovia, tabule, TabTab...)',
                                                           'Porovnat i nastavení stanice (koleje, dopravci, tabule, TabTab...)'),
            code=['Checked = true;', 'CheckState = System.Windows.Forms.CheckState.Checked;'], res=at(12, 186, 400, 19, 7, autosize=True)),
]


def bottom_button(name, text, x, index, event=None, cancel=False):
    code = ['MinimumSize = new System.Drawing.Size(88, 27);']
    if cancel:
        code.append('DialogResult = System.Windows.Forms.DialogResult.Cancel;')
    events = [('Click', EH, event)] if event else []
    return control('ExControls.ExButton', name, text=text, code=code, events=events, res=at(x, 6, 88, 27, index, autosize=True))


buttons = control('System.Windows.Forms.FlowLayoutPanel', 'flpButtons', children=[
    bottom_button('bCancel', ('Zrušiť', 'Zrušit'), 421, 1, cancel=True),
    bottom_button('bOK', ('Porovnať', 'Porovnat'), 327, 0, 'bOK_Click'),
], code=['FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;'],
    res={'AutoSize': ('True', 'bool'), 'Dock': ('Bottom', 'Dock'), 'Location': ('0, 221', P), 'Size': ('512, 39', S), 'TabIndex': ('8', 'int'),
         'Padding': ('3, 3, 3, 3', 'Padding')})

form = control('System.Windows.Forms.Form', 'FCompareSource', children=list(reversed(children)) + [buttons])

generate(form, 'GVDEditor.UI.Compare', OUT, 'System.Windows.Forms.Form', form_code=[
    'AcceptButton = this.bOK;',
    'AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);',
    'AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;',
    'CancelButton = this.bCancel;',
    'ClientSize = new System.Drawing.Size(512, 260);',
    'FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;',
    'MaximizeBox = false;',
    'MinimizeBox = false;',
    'ShowIcon = false;',
    'ShowInTaskbar = false;',
    'StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;',
], form_res={}, form_text=('Porovnať grafikony', 'Porovnat grafikony'))
print('ok')
