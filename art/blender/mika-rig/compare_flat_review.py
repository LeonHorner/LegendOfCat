"""Pair original drawings (top) with flat rig renders (bottom)."""
from PIL import Image, ImageDraw
from pathlib import Path
import sys
root = Path(__file__).resolve().parents[3] / 'Assets/Game/Art/Mika'
atlas=Image.open(root/'mika-movement-candidate.png').convert('RGBA')
sheet=Image.new('RGB',(1200,1120),'#303641')
for index in range(21):
    i=6 if index==16 else index
    x,y=(index%6)*200,(index//6)*280
    if i<16:
        left=i%4*362
        top=round(i//4*271.5)
        source=atlas.crop((left,top,left+362,round((i//4+1)*271.5)))
    else:
        source=Image.open(root/f'Transitions/jump-transition-{i}.png').convert('RGBA')
    render=Image.open(f'/tmp/mika-flat-review/{index:02}.png').convert('RGBA')
    for row,frame in enumerate((source,render)):
        frame=frame.crop(frame.getchannel('A').point(lambda a:255 if a>=32 else 0).getbbox())
        frame.thumbnail((190,125))
        sheet.paste(frame,(x+(200-frame.width)//2,y+16+row*130+(125-frame.height)//2),frame)
    ImageDraw.Draw(sheet).text((x+6,y+2),f'{index:02}',fill='white')
sheet.save(sys.argv[1])
